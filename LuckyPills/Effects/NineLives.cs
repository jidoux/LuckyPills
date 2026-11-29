namespace LuckyPills.Effects;

internal sealed class NineLives(NineLivesConfig config) : IPillEffect {
	private static readonly Dictionary<Player, byte> _playersAndHowManyLivesRemaining = [];

	public bool IsEnabled(Player player) => config.IsEnabled && !_playersAndHowManyLivesRemaining.ContainsKey(player);
	public string DisplayText { get; } = "You've become a cat with 9 lives";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		if (!_playersAndHowManyLivesRemaining.ContainsKey(player)) {
			_playersAndHowManyLivesRemaining.Add(player, 9);
		}
	}

	public void OnDisabled(Player player) {
		_playersAndHowManyLivesRemaining.Remove(player);
	}

	public void OnRoundStarting() {
		_playersAndHowManyLivesRemaining.Clear();
	}

	public static bool ShouldPreventDeath(Player player) {
		if (!_playersAndHowManyLivesRemaining.TryGetValue(player, out byte livesRemaining) || livesRemaining == 1) {
			return false;
		}
		byte currLivesRemaining = (byte)(livesRemaining - 1);
		string hintText = currLivesRemaining == 1
			? "You lost a life... only 1 life left..."
			: $"You lost a life... only {currLivesRemaining} lives left...";
		player.SendHint(hintText, duration: 1.6f);
		_playersAndHowManyLivesRemaining[player] = currLivesRemaining;
		player.Health = 1;
		return true;
	}
}

internal sealed class NineLivesConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 25;
}
