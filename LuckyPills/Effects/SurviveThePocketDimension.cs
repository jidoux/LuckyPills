namespace LuckyPills.Effects;

// Yes its correct that this effect will basically never be enabled, but I think its fun either way.
internal sealed class SurviveThePocketDimension(SurviveThePocketDimensionConfig config) : IPillEffect, IDebugPickPills {
	private static readonly HashSet<Player> _playersToSurviveTheirNextPocketDimensionEscape = [];

	public bool IsEnabled(Player player) => config.IsEnabled && player.HasEffect<CustomPlayerEffects.PocketCorroding>() && !_playersToSurviveTheirNextPocketDimensionEscape.Contains(player);
	public string DisplayText { get; } = "When you exit the pocket dimension you will survive";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		_playersToSurviveTheirNextPocketDimensionEscape.Add(player);
	}

	public void OnRoundStarting() {
		_playersToSurviveTheirNextPocketDimensionEscape.Clear();
	}

	public static bool ShouldPlayerSurviveThisPocketDimensionEscape(Player player) {
		return _playersToSurviveTheirNextPocketDimensionEscape.Remove(player);
	}
}

internal sealed class SurviveThePocketDimensionConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 200; // Intentional since its almost never active anyways (only active when player is in pocket).
}
