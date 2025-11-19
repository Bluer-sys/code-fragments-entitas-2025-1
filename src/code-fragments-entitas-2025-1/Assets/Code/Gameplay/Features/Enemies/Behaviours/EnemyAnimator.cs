using System;
using Code.Gameplay.Common.Visuals;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;



namespace Code.Gameplay.Features.Enemies.Behaviours
{
	public class EnemyAnimator : MonoBehaviour, IDamageTakenAnimator
	{
		private readonly Color _hitColor = new(1f, 0.4f, 0.3f, 1);

		private readonly int _diedHash = Animator.StringToHash("died");

		public Animator Animator;
		public SpriteRenderer SpriteRenderer;
		
		private Tween _hitTween;
		
		private Material Material => SpriteRenderer.material;


		public void PlayDied()
		{
			Animator.SetTrigger(_diedHash);
		}


		public void PlayDamageTaken()
		{
			if (SpriteRenderer == null)
				return;

			if (DOTween.IsTweening(SpriteRenderer))
				return;

			_hitTween = SpriteRenderer.DOColor(_hitColor, 0.15f)
									  .OnComplete(() =>
									  {
										  if (SpriteRenderer != null)
											  _hitTween = SpriteRenderer.DOColor(Color.white, 0.15f)
																		.OnComplete(() => _hitTween = null);
									  });
		}

		private void OnDestroy()
		{
			_hitTween?.Kill();
		}

		public void ResetAll()
		{
			Animator.ResetTrigger(_diedHash);
		}
	}
}
