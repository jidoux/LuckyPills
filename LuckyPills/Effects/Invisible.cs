namespace LuckyPills.Effects;

internal sealed class Invisible(InvisibleConfig config) : IPillEffect {
	// Unsure if this is needed. Might be that the PlayerInfoArea will always be -1 (32-bits of all 1s, aka all the enum flag values).
	private static readonly Dictionary<Player, PlayerInfoArea> _invisiblePlayersWithInfoArea = [];

	public bool IsEnabled(Player player) => config.IsEnabled && player.Team != PlayerRoles.Team.SCPs && !_invisiblePlayersWithInfoArea.ContainsKey(player);
	public string DisplayText { get; } = "You've been turned invisible for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodEffectPool; // Not having this in EveryGoodEffect since it was more fun when the good effect player was visible.

	public void OnEnabled(Player player, int duration) {
		_invisiblePlayersWithInfoArea.Add(player, player.InfoArea);
		player.EnableEffect<CustomPlayerEffects.Fade>(intensity: byte.MaxValue, duration: duration, addDuration: true);
		player.InfoArea = 0;
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		if (_invisiblePlayersWithInfoArea.Remove(player, out PlayerInfoArea playerInfoArea) && player.IsAlive) {
			player.InfoArea = playerInfoArea;

		}
	}

	public void OnRoundStarting() {
		_invisiblePlayersWithInfoArea.Clear();
	}
}

internal sealed class InvisibleConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 20;
	public int MaxDuration { get; set; } = 40;
	public ushort RarityWeight { get; set; } = 90;
}
