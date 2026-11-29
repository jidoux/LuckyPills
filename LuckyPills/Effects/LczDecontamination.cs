using LightContainmentZoneDecontamination;
using MapGeneration;

namespace LuckyPills.Effects;

internal sealed class LczDecontamination(LczDecontaminationConfig config) : IPillEffect {
	// Need to do this since it seems like the decontaimination controller goes off round time, so manipulating the
	// time offset still could allow for it to trigger twice.
	private static bool _hasBeenTriggered;

	public bool IsEnabled(Player player) =>
		player.Zone == FacilityZone.LightContainment && DecontaminationController.Singleton.TimeOffset < 600f && !_hasBeenTriggered && config.IsEnabled;
	public string DisplayText { get; } = "You've triggered Light Containment Zone decontamination";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		if (_hasBeenTriggered) {
			return; // Just in case - mostly just added due to the DisplayNextPill effect
		}
		_hasBeenTriggered = true;
		// must be below 666 and above 660... I didn't test 665. Just an arbitrary offset to trigger 30 second countdown.
		float timeUntilDecontam = 663f;
		float offsetFromStartTime = timeUntilDecontam - (float)Round.Duration.TotalSeconds;
		DecontaminationController.Singleton.TimeOffset += offsetFromStartTime;
	}

	public void OnRoundStarting() {
		_hasBeenTriggered = false;
	}
}

internal sealed class LczDecontaminationConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 40;
}
