using System.Collections.Generic;
using Entitas;



namespace Code.Gameplay.Features.Lifetime.Systems
{
	public class FinalizeHeroDeathProcessingSystem : IExecuteSystem
	{
		private readonly IGroup<GameEntity> _heroes;
		private readonly List<GameEntity> _buffer = new(1);


		public FinalizeHeroDeathProcessingSystem(GameContext game)
		{
			_heroes = game.GetGroup(GameMatcher
				.AllOf(GameMatcher.Hero,
					GameMatcher.Dead,
					GameMatcher.ProcessingDead));
		}


		public void Execute()
		{
			foreach (GameEntity hero in _heroes.GetEntities(_buffer))
				hero.isProcessingDead = false;
		}
	}
}
