using Code.Gameplay.Features.Statuses;
using Code.Gameplay.Features.Statuses.Applier;
using Entitas;

namespace Code.Gameplay.Features.EffectApplication.Systems
{
	public class ApplyStatusesOnProducerWhenTargetDeadSystem : IExecuteSystem
	{
		private readonly GameContext _game;
		private readonly IStatusApplier _statusApplier;
		private readonly IGroup<GameEntity> _entities;

		public ApplyStatusesOnProducerWhenTargetDeadSystem(GameContext game, IStatusApplier statusApplier)
		{
			_game = game;
			_statusApplier = statusApplier;

			_entities = game.GetGroup(GameMatcher
				.AllOf(
					GameMatcher.TargetsBuffer,
					GameMatcher.StatusSetupsOnTargetKilled));
		}


		public void Execute()
		{
			foreach (GameEntity entity in _entities)
				foreach (int targetId in entity.TargetsBuffer)
					foreach (StatusSetup setup in entity.StatusSetupsOnTargetKilled)
					{
						GameEntity target = _game.GetEntityWithId(targetId);
						
						if(!target.isDead)
							continue;
						
						_statusApplier.ApplyStatus(setup, 
							producerId: targetId, 
							targetId: ProducerId(entity));
					}
		}

		private int ProducerId(GameEntity entity)
		{
			return entity.hasProducerId ? entity.ProducerId : entity.Id;
		}
	}
}
