using CustomPlayerEffects;

namespace LuckyPills.Effects;

internal sealed class SwapPositions(SwapPositionsConfig config) : IPillEffect {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled) {
			return false;
		}
		byte counter = 0;
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.IsAlive && currPlayer.Role != PlayerRoles.RoleTypeId.Scp079 && IsFarAway(player.Position, currPlayer.Position)) {
				counter++;
			}
			if (counter > 1) {
				return true;
			}
		}
		return false;
	}

	public string DisplayText { get; } = "You've swapped positions with another random player";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		Player? randomPlayer = GetAllPlayers()
			.Where(x => x.IsAlive && x != player && x.Role != PlayerRoles.RoleTypeId.Scp079 && IsFarAway(player.Position, x.Position))
			.OrderBy(_ => Random.value)
			.FirstOrDefault();
		// Trying again without the IsFarAway check just in case
		randomPlayer ??= GetAllPlayers().FirstOrDefault(x => x.IsInNonScpTeam() && x != player);
		if (randomPlayer is null) {
			Logger.Warn("SwapPositions pill triggered when there is no player. Could be because the other/last player just died, or an error in the code.");
			return;
		}
		if (randomPlayer.HasEffect<PocketCorroding>()) {
			player.EnableEffect<PocketCorroding>();
		}
		(randomPlayer.Position, player.Position) = (player.Position, randomPlayer.Position);
		(randomPlayer.Rotation, player.Rotation) = (player.Rotation, randomPlayer.Rotation);
		(randomPlayer.LookRotation, player.LookRotation) = (player.LookRotation, randomPlayer.LookRotation);
		randomPlayer.SendHint("Painkillers have swapped your position with another player", duration: 4.5f);
	}
}

internal sealed class SwapPositionsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 90;
}
