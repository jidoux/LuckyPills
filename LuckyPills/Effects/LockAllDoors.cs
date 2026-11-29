namespace LuckyPills.Effects;

internal sealed class LockAllDoors(LockAllDoorsConfig config) : IPillEffect {
	private static bool _currentlyLockingTheDoors = false;

	public bool IsEnabled(Player player) => !DestroyAllDoors.WasEveryDoorBrokenAlready && !_currentlyLockingTheDoors && !Warhead.IsDetonationInProgress && config.IsEnabled;
	public string DisplayText { get; } = "You've locked every door for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		_currentlyLockingTheDoors = true;
		foreach (Door door in Map.Doors) {
			door.IsLocked = true;
			Timing.CallDelayed(duration, () => {
				door.IsLocked = false;
			});
		}
		Timing.CallDelayed(duration, static () => {
			_currentlyLockingTheDoors = false;
		});
	}

	public void OnRoundStarting() {
		_currentlyLockingTheDoors = false;
	}
}

internal sealed class LockAllDoorsConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 10;
	public int MaxDuration { get; set; } = 34;
	public ushort RarityWeight { get; set; } = 50;
}
