namespace LuckyPills.Effects;

internal sealed class TriggerEveryElevator(TriggerEveryElevatorConfig config) : IPillEffect {
	private static bool _currentlyMovingElevators = false;

	public bool IsEnabled(Player player) => !_currentlyMovingElevators && config.IsEnabled;
	public string DisplayText { get; } = "You've triggered every elevator";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		PreventThisEffectForTheNextFewSeconds();
		foreach (Elevator elevator in Elevator.List) {
			elevator.SendToNextFloor();
		}
	}

	private static void PreventThisEffectForTheNextFewSeconds() {
		_currentlyMovingElevators = true;
		Timing.CallDelayed(15f, static () => {
			_currentlyMovingElevators = false;
		});

	}
}

internal sealed class TriggerEveryElevatorConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 20;
}
