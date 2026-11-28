namespace LuckyPills.Effects;

internal sealed class AllGoodEffects(AllGoodEffectsConfig config) : IPillEffect {
	private static readonly Lazy<IPillEffect[]> _effectCandidates = new(static () => {
		// I did this mainly because I was scared of static initialization order issues with my singleton AllPillEffects,
		// but this also may be better to not allocate this static field, to be honest.
		return AllPillEffects
			.Where(x => (x.Capabilities & EffectCapabilities.EveryGoodEffect) == EffectCapabilities.EveryGoodEffect)
			.ToArray();
	});

	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've been given every good effect for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		// Need to explicitly ensure the god mode effect activates first to prevent cola + anti cola deaths
		God? godModeEffect = _effectCandidates.Value.OfType<God>().FirstOrDefault();
		if (godModeEffect is not null && godModeEffect.IsEnabled(player)) {
			EnablePillEffect(godModeEffect, player, duration);
		}
		foreach (IPillEffect effect in _effectCandidates.Value) {
			if (effect.IsEnabled(player)) {
				EnablePillEffect(effect, player, duration);
			}
		}
	}
}

internal sealed class AllGoodEffectsConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 20;
	public int MaxDuration { get; set; } = 30;
	public ushort RarityWeight { get; set; } = 10;
}
