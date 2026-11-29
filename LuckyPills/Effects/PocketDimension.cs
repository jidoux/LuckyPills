namespace LuckyPills.Effects;

internal sealed class PocketDimension(PocketDimensionConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	// No DisplayText here, I display it manually.
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		// When this effect is enabled it checks if pocket dimension's room identifier can be found, then teleports the player to it's position.
		// I was previously finding the room manually, which had some freaky issue where players could just have a permanent black screen, idk why.
		if (Random.Range(0, 101) > config.PercentChanceToSendEveryPlayerThere) {
			SendPlayerToPocketDimension(player);
		}
		else {
			SendEveryoneToPocketDimension(player);
		}
	}

	private static void SendPlayerToPocketDimension(Player player) {
		player.SendHint("You've been sent to the pocket dimension");
		player.EnableEffect<CustomPlayerEffects.PocketCorroding>();
	}

	private static void SendEveryoneToPocketDimension(Player player) {
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.IsAlive && currPlayer.Role != PlayerRoles.RoleTypeId.Scp079) {
				currPlayer.EnableEffect<CustomPlayerEffects.PocketCorroding>();
				if (currPlayer != player) {
					currPlayer.SendHint("Someone's Painkillers have sent everyone to the Pocket Dimension", duration: 4);
				}
				else if (currPlayer == player) {
					player.SendHint("You sent everyone to the Pocket Dimension", duration: 4);
				}
			}
		}
	}
}

internal sealed class PocketDimensionConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 85;
	public byte PercentChanceToSendEveryPlayerThere { get; set; } = 5;
}
