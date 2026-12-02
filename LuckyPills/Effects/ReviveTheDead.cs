using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class ReviveTheDead(ReviveTheDeadConfig config) : IPillEffect {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled || !player.IsInNonScpTeam()) {
			return false;
		}
		ushort counter = 0;
		foreach (Player currPlayer in GetAllPlayers()) {
			if (!currPlayer.IsDestroyed && !currPlayer.IsAlive) {
				counter++;
			}
			if (counter >= config.NumDeadPlayersNecessaryToBeEnabled) {
				return true;
			}
		}
		return false;
	}
	public string DisplayText { get; } = "You've revived the dead";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		IEnumerable<Player> playersToRevive = GetAllPlayers()
			.Where(currPlayer => !currPlayer.IsDestroyed && !currPlayer.IsAlive)
			.OrderBy(_ => Random.value)
			.Take(config.MaxDeadPlayersToRevive);
		foreach (Player playerToRevive in playersToRevive) {
			playerToRevive.SetRole(player.Role, RoleChangeReason.Revived, RoleSpawnFlags.AssignInventory);
			Timing.CallDelayed(Timing.WaitForOneFrame, () => {
				playerToRevive.Position = player.Position;
				// Delaying since some "next round" things can also show hint text upon respawn,
				// but this is significantly more important to display.
				Timing.CallDelayed(0.15f, () => {
					playerToRevive.SendHint("Someone's Painkillers have revived the dead", duration: 5);
				});
			});
		}
	}
}

internal sealed class ReviveTheDeadConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 10;
	public int NumDeadPlayersNecessaryToBeEnabled { get; set; } = 3;
	public int MaxDeadPlayersToRevive { get; set; } = 999;
}
