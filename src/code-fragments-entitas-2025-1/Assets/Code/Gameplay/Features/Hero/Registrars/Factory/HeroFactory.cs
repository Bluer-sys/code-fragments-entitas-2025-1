using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Features.CharacterStats;
using Code.Infrastructure.Identifiers;
using UnityEngine;

namespace Code.Gameplay.Features.Hero.Registrars.Factory
{
	public class HeroFactory : IHeroFactory
	{
		private readonly IIdentifierService _identifier;

		public HeroFactory(IIdentifierService identifier)
		{
			_identifier = identifier;
		}
		
		public GameEntity Create(Vector3 at)
		{
			var baseStats = InitStats.EmptyStatDictionary();
			
			return CreateEntity
				   .Empty()
				   .AddId(_identifier.Next())
				   .AddWorldPosition(at)
				   .AddDirection(Vector2.zero)
				   .AddBaseStats(baseStats)
				   .AddStatModifiers(InitStats.EmptyStatDictionary())
				   .AddSpeed(baseStats[Stats.Speed])
				   .AddCurrentHp(baseStats[Stats.MaxHp])
				   .AddMaxHp(baseStats[Stats.MaxHp])
				   .AddViewPath("Gameplay/Hero/hero")
				   .With(x => x.isHero = true)
				   .With(x => x.isTurnedAlongDirection = true)
				   .With(x => x.isMovementAvailable = true)
				   .With(x => x.isDamagable = true)
				;
		}
	}
}
