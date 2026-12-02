namespace LuckyPills.Effects;

internal sealed class Lightweight(LightweightConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled && !player.HasEffect<CustomPlayerEffects.Lightweight>();
	public string DisplayText { get; } = "You've become lightweight for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodAsPermanent; // I wasn't sure if I wanted to put this effect in the "all effects" one.

	public void OnEnabled(Player player, int duration) {
		// Needs to be below intensity 195 or so as thats when you jump so high that you just take fall damage.
		player.EnableEffect<CustomPlayerEffects.Lightweight>(intensity: 180, duration: duration, addDuration: true);
	}
}

internal sealed class LightweightConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 20;
	public int MaxDuration { get; set; } = 90;
	public ushort RarityWeight { get; set; } = 70; // Kinda lame effect so not putting it at 100
}
