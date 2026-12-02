namespace LuckyPills.Effects;

internal sealed class Handcuffed(HandcuffedConfig config) : IPillEffect {
	private readonly HashSet<Player> _cachedHandcuffedPlayers = [];

	public bool IsEnabled(Player player) => config.IsEnabled && player.Team != PlayerRoles.Team.SCPs;
	public string DisplayText { get; } = "You've been handcuffed for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		if (player.IsDisarmed || !player.IsAlive) {
			// Just being defensive... not sure if these are even possible tbh.
			return;
		}
		if (_cachedHandcuffedPlayers.Add(player)) {
			// In an ideal world this would also say that they were disarmed by "Painkillers" or something, but I couldn't
			// figure out how to do that... probably would require a harmony patch or something which I don't want to
			// introduce as a dependency.
			player.IsDisarmed = true;
			player.DropAllItems();
		}
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		// I'd think its fine to not check if the player is alive here... probably doesn't even matter tbh.
		if (_cachedHandcuffedPlayers.Remove(player)) {
			player.IsDisarmed = false;
		}
	}
}

internal sealed class HandcuffedConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 25;
	public int MaxDuration { get; set; } = 60;
	public ushort RarityWeight { get; set; } = 50;
}
