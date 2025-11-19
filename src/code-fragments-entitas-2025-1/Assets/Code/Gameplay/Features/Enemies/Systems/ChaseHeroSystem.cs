using Entitas;
using UnityEngine;



namespace Code.Gameplay.Features.Enemies.Systems
{
	public class ChaseHeroSystem : IExecuteSystem
	{
		private readonly IGroup<GameEntity> _enemies;
		private readonly IGroup<GameEntity> _heroes;


		public ChaseHeroSystem(GameContext game)
		{
			_heroes = game.GetGroup(GameMatcher
				.AllOf(GameMatcher.Hero,
					GameMatcher.WorldPosition));

			_enemies = game.GetGroup(GameMatcher
				.AllOf(GameMatcher.Enemy,
					GameMatcher.WorldPosition));
		}


		public void Execute()
		{
			foreach (GameEntity hero in _heroes)
				foreach (GameEntity enemy in _enemies)
				{
					Vector3 dirToHero = hero.WorldPosition - enemy.WorldPosition;
					Vector3 dirToHeroN = dirToHero.normalized;

					enemy.ReplaceDirection(dirToHeroN);
					enemy.isMoving = true;
				}
		}
	}
}
