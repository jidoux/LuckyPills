using CustomPlayerEffects;
using LightContainmentZoneDecontamination;
using MapGeneration;

namespace LuckyPills.Effects;

// TODO test this for the surface update.
internal sealed class TeleportToRandomRoom(TeleportToRandomRoomConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) => config.IsEnabled && !player.IsNoclipEnabled && !Warhead.IsDetonated && !Warhead.IsDetonationInProgress;
	public string DisplayText { get; } = "You've been teleported to a random room";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None; // Kept out of GoodEffectPool since its still possible to TP to HczWaysideIncinerator

	// These rooms are technically out of the map or will kill you immediately upon teleportation, so.
	private static readonly RoomName?[] _roomsToAvoid = [
		null,
		RoomName.EzEvacShelter,
		RoomName.HczTestroom,
		// Intentionally keeping HczWaysideIncinerator since thats just funny I think to fall in there
		RoomName.Hcz096,
		RoomName.HczArmory,
		RoomName.Lcz330,
		RoomName.Lcz173,
		RoomName.LczArmory,
		RoomName.Lcz914,
		RoomName.HczAcroamaticAbatement,
		RoomName.EzGateB, // Spawns kinda in a wall dont want to to write custom code for this
		RoomName.EzCollapsedTunnel,
	];

	public void OnEnabled(Player player, int duration) {
		Room? randomRoom;
		byte numTries = 0;

		do {
			randomRoom = Map.GetRandomRoom();
			numTries++;
			if (numTries > 50) {
				// Just defensive code, doubt this will get executed.
				Logger.Warn("Could not find a random room from TeleportToRandomRoom - teleporting to current position.");
				player.Position += Vector3.up;
				return;
			}
		}
		while (_roomsToAvoid.Contains(randomRoom?.Name) || (Decontamination.Status == DecontaminationController.DecontaminationStatus.Forced && randomRoom?.Zone == FacilityZone.LightContainment) || !IsFarAway(player.Position, randomRoom?.Position));
		if (randomRoom is not null) {
			if (randomRoom.Name == RoomName.Pocket) {
				player.EnableEffect<PocketCorroding>();
			}
			else if (randomRoom.Name == RoomName.HczRampTunnel) {
				player.Position = randomRoom.Position + Vector3.up + Vector3.up;
			}
			else {
				player.Position = randomRoom.Position + Vector3.up;
			}
		}
		else {
			Logger.Info("RandomRoom is null somehow in TeleportToRandomRoom - should be impossible/bug.");
		}
	}
}

internal sealed class TeleportToRandomRoomConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 90;
}
