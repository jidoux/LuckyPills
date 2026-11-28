namespace LuckyPills.Effects;

internal sealed class HardOfHearing(HardOfHearingConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) => config.IsEnabled && !player.HasEffect<CustomPlayerEffects.Deafened>();
	public string DisplayText { get; } = "You've become hard of hearing for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodAsPermanent;

	public void OnEnabled(Player player, int duration) {
		player.EnableEffect<CustomPlayerEffects.Deafened>(intensity: byte.MaxValue, duration: duration, addDuration: true);
	}
}

internal sealed class HardOfHearingConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 30;
	public int MaxDuration { get; set; } = 90;
	public ushort RarityWeight { get; set; } = 90;
}
