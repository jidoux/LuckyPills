namespace LuckyPills.Effects;

internal sealed class NextRoundDummyPillRound(NextRoundDummyPillRoundConfig config) : IPillEffect {
	private static bool _nextRoundDummyPillRound = false;
	private static bool _thisRoundDummyPillRound = false;

	// Concerned about static initializer + config initializer timings so just making this Lazy. Also intentionally
	// making this static in spite of the issues it will cause with reloading configs mid-round because fixing that
	// issue will be annoying for very little benefit.
	private static readonly Lazy<DummyPills> _dummyPillsInstance = new(static () => {
		return new(Plugin.Singleton.Config.DummyPills);
	});

	public bool IsEnabled(Player player) => !IsSpecialEventHappeningNextRound &&
		!_nextRoundDummyPillRound && config.IsEnabled && Plugin.Singleton.Config.DummyPills.IsEnabled;
	public string DisplayText { get; } = "Something special will happen next round...";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		IsSpecialEventHappeningNextRound = true;
		_nextRoundDummyPillRound = true;
	}

	public static bool ShouldSpawnADummy(Player player) {
		// Technically this checks if the effect is enabled since _thisRoundDummyPillRound is only true if its enabled.
		// Need to check the dummy pills instance for being enabled as well in case the player already has a dummy behind them.
		return _thisRoundDummyPillRound && _dummyPillsInstance.Value.IsEnabled(player) && FiftyPercentChance();
	}

	public void OnRoundStarting() {
		if (_thisRoundDummyPillRound) {
			_thisRoundDummyPillRound = false;
			_nextRoundDummyPillRound = false;
		}
		else if (_nextRoundDummyPillRound) {
			_thisRoundDummyPillRound = true;
			// Intentionally not setting the nextRound to false here to prevent the same special round happening twice in a row.
			IsSpecialEventHappeningNextRound = false;
		}
	}
}

internal sealed class NextRoundDummyPillRoundConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 5;
}
