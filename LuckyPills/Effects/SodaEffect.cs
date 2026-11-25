using CustomPlayerEffects;

namespace LuckyPills.Effects;

internal sealed class SodaEffect(SodaEffectConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've been given the soda effect";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None; // Note: AntiColaEffect is GoodEffect and CandidateForGiveAll, don't give those to soda effect.

	public void OnEnabled(Player player, int duration) {
		byte currentPlayerIntensity = 0;
		if (player.TryGetEffect<Scp207>(out Scp207? effect)) {
			currentPlayerIntensity = effect?.Intensity ?? 0; // my ide says this can return null somehow...
		}

		byte intensityToSet = currentPlayerIntensity;
		if (intensityToSet != byte.MaxValue) {
			intensityToSet += 1;
		}
		player.EnableEffect<Scp207>(intensity: intensityToSet, duration: float.MaxValue, addDuration: true);
	}
}

internal sealed class SodaEffectConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 100;
}
