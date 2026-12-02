namespace LuckyPills.Effects;

internal sealed class EveryPickupTurnsIntoPainkillers(EveryPickupTurnsIntoPainkillersConfig config) : IPillEffect {
	private static readonly HashSet<Player> _playersWhoCanOnlyPickUpPillsForTheRestOfTheGame = [];

	public bool IsEnabled(Player player) => !_playersWhoCanOnlyPickUpPillsForTheRestOfTheGame.Contains(player) && config.IsEnabled;
	public string DisplayText { get; } = "Every item you pick up until the end of the game will turn into painkillers";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		_playersWhoCanOnlyPickUpPillsForTheRestOfTheGame.Add(player);
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		// I only want to stop this effect during a round if the player leaves the game.
		if (player.IsDestroyed) {
			_playersWhoCanOnlyPickUpPillsForTheRestOfTheGame.Remove(player);
		}
	}

	public static bool ShouldPickupTurnIntoPills(Player player) => _playersWhoCanOnlyPickUpPillsForTheRestOfTheGame.Contains(player);

	public void OnRoundStarting() {
		_playersWhoCanOnlyPickUpPillsForTheRestOfTheGame.Clear();
	}
}

internal sealed class EveryPickupTurnsIntoPainkillersConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 100;
}
