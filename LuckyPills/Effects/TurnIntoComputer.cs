using PlayerRoles;
using PlayerRoles.PlayableScps.Scp079;

namespace LuckyPills.Effects;

internal sealed class TurnIntoComputer(TurnIntoComputerConfig config) : IPillEffect {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled || player.Team == Team.SCPs) {
			return false;
		}
		// At least 3 class D/scientists
		byte relevantPlayers = 0;
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.Role == RoleTypeId.Scp079) {
				return false;
			}
			if (relevantPlayers <= 3 && (currPlayer.Role == RoleTypeId.ClassD || currPlayer.Role == RoleTypeId.Scientist)) {
				relevantPlayers++;
			}
		}
		byte engagedCount = 0;
		foreach (Generator generator in Map.Generators) {
			if (generator.Engaged) {
				engagedCount++;
			}
		}
		return engagedCount < 3 && relevantPlayers > 3;
	}

	public string DisplayText { get; } = "You've turned into SCP-079";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		player.SetRole(RoleTypeId.Scp079, RoleChangeReason.ItemUsage, RoleSpawnFlags.All);
		Timing.CallDelayed(Timing.WaitForOneFrame, () => {
			// Waiting 1 frame to avoid timing issues with SetRole, mostly defensive I just don't know.
			if (TryGetScp079TierManager(player.RoleBase, out Scp079TierManager? tierManager)) {
				SetScp079ExpLevel(tierManager, 10000);
			}
		});
	}
}

internal sealed class TurnIntoComputerConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 10;
}
