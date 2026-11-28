namespace LuckyPills.Effects;

internal sealed class NextRoundGoodEffectsOnly(NextRoundGoodEffectsOnlyConfig config) : IPillEffect {
	private static bool _nextRoundGoodEffectsOnly = false;
	private static bool _thisRoundGoodEffectsOnlyRound = false;

	public bool IsEnabled(Player player) => !IsSpecialEventHappeningNextRound
		&& !_nextRoundGoodEffectsOnly && Plugin.Singleton.Config.GoodEffectsOnly.IsEnabled && config.IsEnabled;
	public string DisplayText { get; } = "Something special will happen next round...";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		IsSpecialEventHappeningNextRound = true;
		_nextRoundGoodEffectsOnly = true;
	}

	public static void NextRoundGoodEffectsOnlyBehavior(Player player) {
		if (_thisRoundGoodEffectsOnlyRound) {
			LogCallIfDebug();
			new GoodEffectsOnly(Plugin.Singleton.Config.GoodEffectsOnly).OnEnabled(player, int.MaxValue);
		}
	}

	public void OnRoundStarting() {
		if (_thisRoundGoodEffectsOnlyRound) {
			_thisRoundGoodEffectsOnlyRound = false;
			_nextRoundGoodEffectsOnly = false;
		}
		else if (_nextRoundGoodEffectsOnly) {
			_thisRoundGoodEffectsOnlyRound = true;
			// Intentionally not setting the nextRound to false here to prevent the same special round happening twice in a row.
			IsSpecialEventHappeningNextRound = false;
		}
	}
}

internal sealed class NextRoundGoodEffectsOnlyConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 5;
}
