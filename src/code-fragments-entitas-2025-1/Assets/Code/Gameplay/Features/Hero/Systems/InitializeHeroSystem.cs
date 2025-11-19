using Code.Gameplay.Features.Abilities.Factory;
using Code.Gameplay.Features.Hero.Registrars.Factory;
using Code.Gameplay.Features.Statuses;
using Code.Gameplay.Features.Statuses.Applier;
using Code.Gameplay.Levels;
using Entitas;

namespace Code.Gameplay.Features.Hero.Systems
{
	public class InitializeHeroSystem : IInitializeSystem
	{
		private readonly IHeroFactory _heroFactory;
		private readonly ILevelDataProvider _levelDataProvider;
		private readonly IAbilityFactory _abilityFactory;
		private readonly IStatusApplier _statusApplier;

		public InitializeHeroSystem(IHeroFactory heroFactory, ILevelDataProvider levelDataProvider, IAbilityFactory abilityFactory, IStatusApplier statusApplier)
		{
			_heroFactory = heroFactory;
			_levelDataProvider = levelDataProvider;
			_abilityFactory = abilityFactory;
			_statusApplier = statusApplier;
		}
		
		public void Initialize()
		{
			GameEntity hero = _heroFactory.Create(_levelDataProvider.StartPoint);
			
			_abilityFactory.CreateGarlicAuraAbility();
			
			_statusApplier.ApplyStatus(new StatusSetup()
			{
				StatusTypeId = StatusTypeId.ExplosiveEnchant
			}, hero.Id, hero.Id);
		}
	}
}
