using System;
using System.Collections.Generic;
using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Features.CharacterStats;
using Code.Gameplay.Features.Effects;
using Code.Infrastructure.Identifiers;
using UnityEngine;

namespace Code.Gameplay.Features.Enemies.Registrars.Factory
{
	public class EnemyFactory : IEnemyFactory
	{
		private readonly IIdentifierService _identifier;

		public EnemyFactory(IIdentifierService identifier)
		{
			_identifier = identifier;
		}
		
		public GameEntity Create(EnemyTypeId typeId, Vector3 at)
		{
			switch (typeId)
			{
				case EnemyTypeId.Goblin:
					return CreateGoblin(at);
			}
			
			throw new Exception($"Enemy with type {typeId} not found");
		}

		private GameEntity CreateGoblin(Vector3 at)
		{
			var baseStats = InitStats.EmptyStatDictionary();
			
			return CreateEntity
				   .Empty()
				   .AddId(_identifier.Next())
				   .AddEnemyTypeId(EnemyTypeId.Goblin)
				   .AddWorldPosition(at)
				   .AddDirection(Vector2.zero)
				   .AddBaseStats(baseStats)
				   .AddStatModifiers(InitStats.EmptyStatDictionary())
				   .AddSpeed(baseStats[Stats.Speed])
				   .AddCurrentHp(baseStats[Stats.MaxHp])
				   .AddMaxHp(baseStats[Stats.MaxHp])
				   .AddEffectSetups(new List<EffectSetup>{ new() {EffectTypeId = EffectTypeId.Damage, Value = baseStats[Stats.Damage] }})
				   .AddLayerMask(CollisionLayer.Hero.AsMask())
				   .AddViewPath("Gameplay/Enemies/Goblins/Torch/goblin_torch_blue")
				   .With(x => x.isEnemy = true)
				   .With(x => x.isTurnedAlongDirection = true)
				   .With(x => x.isMovementAvailable = true)
				   .With(x => x.isDamagable = true)
				;
		}
	}
}
