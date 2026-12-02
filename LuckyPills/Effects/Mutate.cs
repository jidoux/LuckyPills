using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class Mutate(MutateConfig config) : IPillEffect, IDebugPickPills {
	private readonly Dictionary<Player, RoleTypeId> _cachedRoles = [];

	public bool IsEnabled(Player player) {
		if (!config.IsEnabled || player.Team == Team.SCPs || _cachedRoles.ContainsKey(player)) {
			return false;
		}
		byte counter = 0;
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.IsInNonScpTeam()) {
				counter++;
			}
			if (counter > 1) {
				return true;
			}
		}
		return false;
	}
	public string DisplayText { get; } = "You've been mutated for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodAsPermanent;

	public void OnEnabled(Player player, int duration) {
		if (!_cachedRoles.ContainsKey(player)) {
			_cachedRoles.Add(player, player.Role);
			player.DropAllItems();
			player.SetRole(RoleTypeId.Scp0492, RoleChangeReason.ItemUsage, RoleSpawnFlags.None);
		}
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		if (_cachedRoles.Remove(player, out RoleTypeId role) && !player.IsDestroyed && player.IsAlive && player.Role == RoleTypeId.Scp0492 && !playerDying) {
			// Always remove them from the role cache, but if they are dead or became someone other than SCP-049-2,
			// then just dont touch their role.
			player.SetRole(role, RoleChangeReason.ItemUsage, RoleSpawnFlags.None);
		}
	}

	public void OnRoundStarting() {
		_cachedRoles.Clear();
	}
}

internal sealed class MutateConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 9;
	public int MaxDuration { get; set; } = 36;
	public ushort RarityWeight { get; set; } = 80;
}
