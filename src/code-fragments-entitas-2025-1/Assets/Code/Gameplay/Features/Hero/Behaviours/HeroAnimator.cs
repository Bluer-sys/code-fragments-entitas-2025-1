using System;
using Code.Gameplay.Common.Visuals;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;



namespace Code.Gameplay.Features.Hero.Behaviours
{
	public class HeroAnimator : MonoBehaviour, IDamageTakenAnimator
	{
		private readonly Color _hitColor = new(0.7f, 0.5f, 0.3f, 1);

		private readonly int _isMovingHash = Animator.StringToHash("isMoving");
		private readonly int _attackHash = Animator.StringToHash("attack");
		private readonly int _diedHash = Animator.StringToHash("died");

		public Animator Animator;
		public SpriteRenderer SpriteRenderer;
		
		private Tween _hitTween;
		
		private Material Material => SpriteRenderer.material;


		public void PlayMove()
		{
			Animator.SetBool(_isMovingHash, true);
		}


		public void PlayIdle()
		{
			Animator.SetBool(_isMovingHash, false);
		}


		public void PlayAttack()
		{
			Animator.SetTrigger(_attackHash);
		}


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
			Animator.ResetTrigger(_attackHash);
			Animator.ResetTrigger(_diedHash);
		}
	}
}
