using CustomPlayerEffects;

namespace LuckyPills.Effects;

internal sealed class TeleportToRandomNonScp(TeleportToRandomNonScpConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled || player.Team == PlayerRoles.Team.SCPs) {
			return false;
		}
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.IsInNonScpTeam() && currPlayer != player && IsFarAway(player.Position, currPlayer.Position)) {
				return true;
			}
		}
		return false;
	}
	public string DisplayText { get; } = "You've been teleported to a random non-SCP";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		Player? randomPlayer = GetAllPlayers()
			.Where(currPlayer => currPlayer.IsInNonScpTeam() && currPlayer != player && IsFarAway(player.Position, currPlayer.Position))
			.OrderBy(_ => Random.value)
			.FirstOrDefault();
		randomPlayer ??= GetAllPlayers().FirstOrDefault(x => x.IsInNonScpTeam() && x != player);
		if (randomPlayer is null) {
			Logger.Warn("TeleportToRandomNonScp pill triggered when there is no player. Could be because the other/last player just died, or an error in the code.");
			return;
		}
		if (randomPlayer.HasEffect<PocketCorroding>()) { // Just in case.. I mean you never know lol
			player.EnableEffect<PocketCorroding>();
		}
		player.Position = randomPlayer.Position + Vector3.up; // not sure if the +1 is needed for this.. some other teleports sent you thru the floor.
	}
}

internal sealed class TeleportToRandomNonScpConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 102;
}
