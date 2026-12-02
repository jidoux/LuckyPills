namespace LuckyPills.Effects;

internal sealed class OpenAnything(OpenAnythingConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled
		&& !Warhead.IsDetonated && !Warhead.IsDetonationInProgress && !DestroyAllDoors.WasEveryDoorBrokenAlready && !player.IsBypassEnabled;
	public string DisplayText { get; } = "You can open anything without keycards for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool | EffectCapabilities.GoodAsPermanent;

	public void OnEnabled(Player player, int duration) {
		player.IsBypassEnabled = true;
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		player.IsBypassEnabled = false;
	}
}

internal sealed class OpenAnythingConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 90;
	public int MaxDuration { get; set; } = 600;
	public ushort RarityWeight { get; set; } = 90;
}
