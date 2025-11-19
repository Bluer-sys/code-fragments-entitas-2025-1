using System.Collections.Generic;
using Code.Gameplay.Features.Effects;
using Entitas;

namespace Code.Gameplay.Features.Statuses.Systems.StatusVisuals
{
	public class UnapplyMaxHpIncreaseVisualsSystem : ReactiveSystem<GameEntity>
	{
		public UnapplyMaxHpIncreaseVisualsSystem(GameContext game) : base(game) {}

		protected override ICollector<GameEntity> GetTrigger(IContext<GameEntity> context)
		{
			return context.CreateCollector(
				GameMatcher
					.AllOf(
						GameMatcher.MaxHpIncrease,
						GameMatcher.Status, 
						GameMatcher.Unapplied)
					.Added());
		}

		protected override bool Filter(GameEntity entity)
		{
			return entity.isStatus && entity.isMaxHpIncrease && entity.hasTargetId;
		}

		protected override void Execute(List<GameEntity> statuses)
		{
			foreach (GameEntity status in statuses)
			{
				var target = status.Target();

				if (target is { hasStatusVisuals: true })
					target.StatusVisuals.UnapplyMaxHpIncrease();
			}
		}
	}
}
