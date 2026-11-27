namespace LuckyPills.Effects;

internal sealed class NextRoundInstaDeadman(NextRoundInstaDeadmanConfig config) : IPillEffect {
	private static bool _instaDeadmanNextRound = false;
	private static bool _instaDeadmanThisRound = false;

	public bool IsEnabled(Player player) => !IsSpecialEventHappeningNextRound &&
		!_instaDeadmanNextRound && config.IsEnabled;
	public string DisplayText { get; } = "Something special will happen next round...";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		IsSpecialEventHappeningNextRound = true;
		_instaDeadmanNextRound = true;
	}

	public static void NextRoundInstaDeadmanBehavior() {
		if (_instaDeadmanThisRound) {
			LogCallIfDebug();

			Timing.CallDelayed(0.1f, CheckWarheadInitialization);
		}
	}

	private static void CheckWarheadInitialization() {
		LogCallIfDebug();

		if (!_instaDeadmanThisRound) {
			return;
		}
		if (!AlphaWarheadController.SingletonSet) {
			Timing.CallDelayed(0.1f, CheckWarheadInitialization);
			return;
		}

		try {
			DeadmanSwitch.InitiateProtocol();
		}
		catch (Exception ex) {
			Logger.Error(ex);
		}
		LogCallIfDebug($"We are exiting {System.Reflection.MethodBase.GetCurrentMethod()?.Name}");
	}

	public void OnRoundStarting() {
		LogCallIfDebug();

		if (_instaDeadmanThisRound) {
			_instaDeadmanThisRound = false;
			_instaDeadmanNextRound = false;
		}
		else if (_instaDeadmanNextRound) {
			_instaDeadmanThisRound = true;
			// Intentionally not setting the nextRound to false here to prevent the same special round happening twice in a row.
			IsSpecialEventHappeningNextRound = false;
		}
	}
}

internal sealed class NextRoundInstaDeadmanConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 5;
}
