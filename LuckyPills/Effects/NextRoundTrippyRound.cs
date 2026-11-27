namespace LuckyPills.Effects;

internal sealed class NextRoundTrippyRound(NextRoundTrippyRoundConfig config) : IPillEffect {
	private static bool _nextRoundTrippyRound = false;
	private static bool _thisRoundTrippyRound = false;

	public bool IsEnabled(Player player) => !IsSpecialEventHappeningNextRound &&
		!_nextRoundTrippyRound && config.IsEnabled;
	public string DisplayText { get; } = "Something special will happen next round...";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		IsSpecialEventHappeningNextRound = true;
		_nextRoundTrippyRound = true;
	}

	public static void NextRoundTrippyRoundBehavior(Player player) {
		if (_thisRoundTrippyRound) {
			LogCallIfDebug();
			player.SendHint("Someone's Painkillers from last round has triggered a trippy round", duration: 5f);
			// Gives inverted movement... see InvertedMovement.cs for explanation on why this works (might break in future).
			player.EnableEffect<CustomPlayerEffects.Slowness>(intensity: 200, duration: 3600f, addDuration: true);
			player.Gravity = new Vector3(0f, -2f, -0f);
		}
	}

	public void OnRoundStarting() {
		if (_thisRoundTrippyRound) {
			_thisRoundTrippyRound = false;
			_nextRoundTrippyRound = false;
		}
		else if (_nextRoundTrippyRound) {
			_thisRoundTrippyRound = true;
			// Intentionally not setting the nextRound to false here to prevent the same special round happening twice in a row.
			IsSpecialEventHappeningNextRound = false;
		}
	}
}

internal sealed class NextRoundTrippyRoundConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 2; // This effect was quite disliked so I'm keeping it super duper rare.
}
