using System;
using Code.Common.Entity;
using Code.Common.Extensions;
using Code.Gameplay.Features.Enchants;
using Code.Infrastructure.Identifiers;

namespace Code.Gameplay.Features.Statuses.Factory
{
	public class StatusFactory : IStatusFactory
	{
		private readonly IIdentifierService _identifier;

		public StatusFactory(IIdentifierService identifier)
		{
			_identifier = identifier;
		}

		public GameEntity CreateStatus(StatusSetup setup, int producerId, int targetId)
		{
			GameEntity status;
			
			switch (setup.StatusTypeId)
			{
				case StatusTypeId.Poison:
					status = CreatePoisonStatus(setup, producerId, targetId);
					break;
				
				case StatusTypeId.Freeze:
					status = CreateFreezeStatus(setup, producerId, targetId);
					break;
				
				case StatusTypeId.SpeedUp:
					status = CreateSpeedUpStatus(setup, producerId, targetId);
					break;
				
				case StatusTypeId.MaxHpIncrease:
					status = CreateMaxHpIncreaseStatus(setup, producerId, targetId);
					break;
				
				case StatusTypeId.Invulnerability:
					status = CreateInvulnerabilityStatus(setup, producerId, targetId);
					break;
				
				case StatusTypeId.PoisonEnchant:
					status = CreatePoisonEnchantStatus(setup, producerId, targetId);
					break;
				
				case StatusTypeId.ExplosiveEnchant:
					status = CreateExplosiveEnchantStatus(setup, producerId, targetId);
					break;
				
				default:
					throw new Exception($"Effect with type id {setup.StatusTypeId} does not exist");
			}

			status
				.With(x => x.AddDuration(setup.Duration), when: setup.Duration > 0)
				.With(x => x.AddTimeLeft(setup.Duration), when: setup.Duration > 0)
				.With(x => x.AddPeriod(setup.Period), when: setup.Period > 0)
				.With(x => x.AddTimeSinceLastTick(0), when: setup.Period > 0)
				;
			
			return status;
		}

		private GameEntity CreateInvulnerabilityStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.Invulnerability)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isInvulnerability = true)
				;
		}

		private GameEntity CreateMaxHpIncreaseStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.MaxHpIncrease)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isMaxHpIncrease = true)
				;
		}

		private GameEntity CreateSpeedUpStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.SpeedUp)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isSpeedUp = true)
				;
		}

		private GameEntity CreatePoisonStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.Poison)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isPoison = true)
				;
		}

		private GameEntity CreateFreezeStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.Freeze)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isFreeze = true)
				;
		}

		private GameEntity CreatePoisonEnchantStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.PoisonEnchant)
							   .AddEnchantTypeId(EnchantTypeId.PoisonArmaments)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isPoisonEnchant = true)
				;
		}

		private GameEntity CreateExplosiveEnchantStatus(StatusSetup setup, int producerId, int targetId)
		{
			return CreateEntity.Empty()
							   .AddId(_identifier.Next())
							   .AddStatusTypeId(StatusTypeId.ExplosiveEnchant)
							   .AddEnchantTypeId(EnchantTypeId.ExplosiveArmaments)
							   .AddEffectValue(setup.Value)
							   .AddProducerId(producerId)
							   .AddTargetId(targetId)
							   .With(x => x.isStatus = true)
							   .With(x => x.isExplosiveEnchant = true)
				;
		}
	}
}
