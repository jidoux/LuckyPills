using Interactables.Interobjects.DoorUtils;
using Mirror;

namespace LuckyPills.Effects;

internal sealed class DestroyAllDoors(DestroyAllDoorsConfig config) : IPillEffect {
	public static bool WasEveryDoorBrokenAlready = false;

	public bool IsEnabled(Player player) => !WasEveryDoorBrokenAlready && !Warhead.IsDetonationInProgress && config.IsEnabled;
	public string DisplayText { get; } = "You've destroyed every door";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		if (WasEveryDoorBrokenAlready) {
			return; // Just in case - mostly just added due to the DisplayNextPill effect
		}
		DestroyAllTheDoors();
	}

	private static void DestroyAllTheDoors() {
		WasEveryDoorBrokenAlready = true;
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

	public void OnRoundStarting() {
		WasEveryDoorBrokenAlready = false;
	}
}

internal sealed class DestroyAllDoorsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 55;
}
