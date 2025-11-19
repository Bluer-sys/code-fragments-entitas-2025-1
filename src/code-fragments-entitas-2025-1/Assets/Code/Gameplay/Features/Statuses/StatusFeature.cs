using Code.Gameplay.Features.Statuses.Systems;
using Code.Infrastructure.Systems;

namespace Code.Gameplay.Features.Statuses
{
	public sealed class StatusFeature : Feature
	{
		public StatusFeature(ISystemFactory systems)
		{
			Add(systems.Create<StatusDurationSystem>());
			Add(systems.Create<PeriodicDamageStatusSystem>());
			Add(systems.Create<ApplyFreezeStatusSystem>());
			Add(systems.Create<ApplySpeedUpStatusOnProducerSystem>());
			Add(systems.Create<ApplyMaxHpIncreaseStatusOnProducerSystem>());
			Add(systems.Create<ApplyInvulnerabilityStatusSystem>());
			
			Add(systems.Create<UnapplyInvulnerabilityStatusSystem>());
			
			Add(systems.Create<StatusVisualsFeature>());
			
			Add(systems.Create<CleanupUnappliedStatusLinkedChanges>());
			Add(systems.Create<CleanupUnappliedStatuses>());
		}
	}
}
