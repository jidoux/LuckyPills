using CustomPlayerEffects;
using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class TeleportTo096(TeleportTo096Config config) : IPillEffect {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled || player.Team == Team.SCPs) {
			return false;
		}
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.Role == RoleTypeId.Scp096 && currPlayer != player && IsFarAway(player.Position, currPlayer.Position)) {
				return true;
			}
		}
		return false;
	}

	public string DisplayText { get; } = "You've been teleported to SCP-096";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		Player? randomScp096 = GetAllPlayers()
			.Where(currPlayer => currPlayer.Role == RoleTypeId.Scp096 && currPlayer != player && IsFarAway(player.Position, currPlayer.Position))
			.OrderBy(_ => Random.value)
			.FirstOrDefault();
		// Trying again without the IsFarAway check just in case
		randomScp096 ??= GetAllPlayers().FirstOrDefault(x => x.Role == RoleTypeId.Scp096 && x != player);
		if (randomScp096 is null) {
			Logger.Warn("TeleportTo096 pill triggered when there is no SCP-096. Could be because SCP-096 just died, or an error in the code.");
			return;
		}
		if (randomScp096.HasEffect<PocketCorroding>()) { // Just in case.. I mean you never know lol
			player.EnableEffect<PocketCorroding>();
		}
		player.Position = randomScp096.Position + Vector3.up; // not sure if the +1 is needed for this.. some other teleports sent you thru the floor.
	}
}

internal sealed class TeleportTo096Config {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 100;
}
