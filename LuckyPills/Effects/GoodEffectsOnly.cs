using System.Diagnostics.CodeAnalysis;

namespace LuckyPills.Effects;

internal sealed class GoodEffectsOnly(GoodEffectsOnlyConfig config) : IPillEffect {
	private static readonly Lazy<IPillEffect[]> _effectCandidates = new(static () => {
		// I did this mainly because I was scared of static initialization order issues with my singleton AllPillEffects,
		// but this also may be better to not allocate this static field, to be honest.
		return AllPillEffects
			.Where(x => (x.Capabilities & EffectCapabilities.GoodEffectPool) == EffectCapabilities.GoodEffectPool)
			.ToArray();
	});

	private static readonly HashSet<Player> _playersReceivingGoodEffects = [];

	public bool IsEnabled(Player player) => !_playersReceivingGoodEffects.Contains(player) && config.IsEnabled;
	public string DisplayText { get; } = "Every pill you take until the end of the game will be something good";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect; // Can't be in GoodEffectPool

	public void OnEnabled(Player player, int duration) {
		_playersReceivingGoodEffects.Add(player);
	}

	// NOTE: I decided that this should NOT call OnDisabled, and instead it will actually be active until the
	// rest of the game. However if it did call OnDisabled it would just remove the player from the HashSet.

	public static bool TryGetGoodEffectIfPlayerIsOnlyReceivingGoodEffects(Player player, [NotNullWhen(true)] out IPillEffect? goodEffect) {
		goodEffect = null;
		if (_playersReceivingGoodEffects.Contains(player)) {
			goodEffect = _effectCandidates.Value.Where(x => x.IsEnabled(player)).OrderBy(_ => Random.value).FirstOrDefault();
			// Intentionally returning true in the case of null because we want to not enable any effects over
			// picking an effect which isn't intended.
			return true;
		}
		return false;
	}

	public void OnRoundStarting() {
		_playersReceivingGoodEffects.Clear();
	}
}

internal sealed class GoodEffectsOnlyConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 80;
}
