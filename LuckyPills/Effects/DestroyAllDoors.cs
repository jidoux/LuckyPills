using Interactables.Interobjects.DoorUtils;
using Mirror;

namespace LuckyPills.Effects;

internal sealed class DestroyAllDoors(DestroyAllDoorsConfig config) : IPillEffect {
	private static bool _wasEveryDoorBrokenAlready = false;

	public bool IsEnabled(Player player) => !_wasEveryDoorBrokenAlready && !Warhead.IsDetonationInProgress && config.IsEnabled;
	public string DisplayText { get; } = "You've destroyed every door";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		DestroyAllTheDoors();
	}

	private static void DestroyAllTheDoors() {
		_wasEveryDoorBrokenAlready = true;
		foreach (DoorVariant doorVariant in Map.Doors.Select(x => x.Base)) {
			if (doorVariant is Interactables.Interobjects.BreakableDoor damagableDoor) {
				damagableDoor.ServerDamage(float.MaxValue, DoorDamageType.ServerCommand);
			}
			else if (doorVariant is Interactables.Interobjects.CheckpointDoor checkpointDoor) {
				checkpointDoor.ServerDamage(float.MaxValue, DoorDamageType.ServerCommand);
			}
			if (doorVariant is Interactables.Interobjects.PryableDoor pryableDoor) {
				// Destroying the surface gates and other pryable doors.
				NetworkServer.Destroy(pryableDoor.gameObject);
			}
		}
	}

	private static void UnsetDestroyedDoors() {
		_wasEveryDoorBrokenAlready = false;
	}

	public void OnRoundStarting() {
		UnsetDestroyedDoors();
	}
}

internal sealed class DestroyAllDoorsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 55;
}
