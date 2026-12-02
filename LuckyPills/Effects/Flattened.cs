namespace LuckyPills.Effects;

internal sealed class Flattened(FlattenedConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled && player.HasDefaultScaleAndGravity();
	public string DisplayText { get; } = "You've been flattened for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodAsPermanent | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		player.Scale = new Vector3(1f, 0.25f, 1f);
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		player.Scale = DefaultPlayerScale;
	}
}

internal sealed class FlattenedConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 15;
	public int MaxDuration { get; set; } = 120;
	public ushort RarityWeight { get; set; } = 95;
}
