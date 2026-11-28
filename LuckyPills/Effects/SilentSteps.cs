namespace LuckyPills.Effects;

internal sealed class SilentSteps(SilentStepsConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled && !player.HasEffect<CustomPlayerEffects.SilentWalk>();
	public string DisplayText { get; } = "You've been given silent steps for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.GoodAsPermanent | EffectCapabilities.GoodAsPermanent | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		player.EnableEffect<CustomPlayerEffects.SilentWalk>(intensity: byte.MaxValue, duration: duration, addDuration: true);
	}

	public void OnDisabled(Player player) {
		player.Gravity = DefaultPlayerGravity;
	}
}

internal sealed class SilentStepsConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 30;
	public int MaxDuration { get; set; } = 240;
	public ushort RarityWeight { get; set; } = 85;
}
