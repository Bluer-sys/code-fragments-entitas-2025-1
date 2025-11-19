using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Cameras.Provider;
using Code.Gameplay.Common.Time;
using Code.Gameplay.Features.Enemies.Registrars.Factory;
using Entitas;
using UnityEngine;

namespace Code.Gameplay.Features.Enemies.Systems
{
	public class EnemySpawnSystem : IExecuteSystem, IInitializeSystem
	{
		private const float SpawnDistanceGap = 0.5f;

		private readonly ITimeService _time;
		private readonly IEnemyFactory _enemyFactory;
		private readonly ICameraProvider _cameraProvider;
		private readonly IGroup<GameEntity> _timers;
		private readonly IGroup<GameEntity> _heroes;

		public EnemySpawnSystem(GameContext game, ITimeService time, IEnemyFactory enemyFactory, ICameraProvider cameraProvider)
		{
			_time = time;
			_enemyFactory = enemyFactory;
			_cameraProvider = cameraProvider;

			_timers = game.GetGroup(GameMatcher.SpawnTimer);
			_heroes = game.GetGroup(GameMatcher
				.AllOf(
					GameMatcher.Hero,
					GameMatcher.WorldPosition));
		}

		public void Initialize()
		{
			// TODO: Move to InitializeSpawnTimerSystem
			CreateEntity.Empty().AddSpawnTimer(GameplayConstants.EnemySpawnTimer);
		}

		public void Execute()
		{
			foreach (GameEntity hero in _heroes)
				foreach (GameEntity timer in _timers)
				{
					timer.ReplaceSpawnTimer(timer.SpawnTimer - _time.DeltaTime);
				
					if(timer.SpawnTimer <= 0)
					{
						_enemyFactory.Create(EnemyTypeId.Goblin, at: RandomSpawnPosition(hero.WorldPosition));
						timer.ReplaceSpawnTimer(GameplayConstants.EnemySpawnTimer);
					}
				}
		}

		private Vector2 RandomSpawnPosition(Vector2 aroundPosition)
		{
			bool startWithHorizontal = Random.Range(0, 2) == 0;

			return startWithHorizontal
					   ? HorizontalSpawnPosition(aroundPosition)
					   : VerticalSpawnPosition(aroundPosition);
		}

		private Vector2 HorizontalSpawnPosition(Vector2 aroundPosition)
		{
			Vector2[] horizontalDirections = { Vector2.left, Vector2.right };
			Vector2 primaryDirection = horizontalDirections.PickRandom();

			float horizontalOffsetDistance = _cameraProvider.WorldScreenWidth / 2 + SpawnDistanceGap;
			float verticalRandomOffset = Random.Range(-_cameraProvider.WorldScreenHeight / 2, _cameraProvider.WorldScreenHeight / 2);

			return aroundPosition + primaryDirection * horizontalOffsetDistance + Vector2.up * verticalRandomOffset;
		}

		private Vector2 VerticalSpawnPosition(Vector2 aroundPosition)
		{
			Vector2[] verticalDirections = { Vector2.up, Vector2.down };
			Vector2 primaryDirection = verticalDirections.PickRandom();

			float verticalOffsetDistance = _cameraProvider.WorldScreenHeight / 2 + SpawnDistanceGap;
			float horizontalRandomOffset = Random.Range(-_cameraProvider.WorldScreenWidth / 2, _cameraProvider.WorldScreenWidth / 2);

			return aroundPosition + primaryDirection * verticalOffsetDistance + Vector2.right * horizontalRandomOffset;
		}
	}
}
