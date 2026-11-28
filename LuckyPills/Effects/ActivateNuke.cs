namespace LuckyPills.Effects;

internal sealed class ActivateNuke(ActivateNukeConfig config) : IPillEffect {
	// Arbitrary choice to make it only active if nothing for nuke was activated... makes it more exciting when
	// it happens (and makes more sense to me, personally).
	public bool IsEnabled(Player player) => !Warhead.LeverStatus && !Warhead.IsAuthorized && !Warhead.IsDetonated && !Warhead.IsDetonationInProgress && config.IsEnabled;
	public string DisplayText { get; } = "You've activated the nuclear warhead";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		// I want to delay this by a frame so it happens after the doors get destroyed for the "all effects" effect.
		Timing.CallDelayed(Timing.WaitForOneFrame, () => {
			Warhead.LeverStatus = true; // Turning on the nuke in nuke room
			Warhead.IsAuthorized = true; // Unlocking the surface panel
			if (Random.value < 0.005f) {
				Warhead.Detonate();
			}
			else {
				Warhead.Start(isAutomatic: false, suppressSubtitles: false, activator: player);
			}
		});
	}
}

internal sealed class ActivateNukeConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 40;
}
