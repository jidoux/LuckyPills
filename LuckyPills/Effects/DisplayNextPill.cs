using System.Diagnostics.CodeAnalysis;

namespace LuckyPills.Effects;

internal sealed class DisplayNextPill(DisplayNextPillConfig config) : IPillEffect, IDebugPickPills {
	private static readonly Dictionary<Player, IPillEffect> _playersWithTheirNextEffect = [];

	public bool IsEnabled(Player player) => config.IsEnabled && !_playersWithTheirNextEffect.ContainsKey(player) && EnabledEffectsLength > 30;
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		IPillEffect? nextPill;
		byte numAttempts = 0;
		do {
			nextPill = PillEffectOrchestrator.GetRandomPillEffect(player);
			numAttempts++;
			if (numAttempts > 25) {
				if (Plugin.Singleton.Config.BallVomit.IsEnabled) {
					nextPill = new BallVomit(Plugin.Singleton.Config.BallVomit);
				}
				else {
					nextPill = new AntiColaEffect(Plugin.Singleton.Config.AntiColaEffect);
				}
				break;
			}
		} while (nextPill is DisplayNextPill || nextPill is BecomeGuard);

		if (nextPill is null) {
			Logger.Warn("DisplayNextPill called, but we tried to get a pill to display and nothing was enabled lol");
			_playersWithTheirNextEffect.Remove(player);
			return;
		}
		_playersWithTheirNextEffect[player] = nextPill;
		player.SendHint($"A seer has predicted that your next pill effect will be {nextPill.GetType().Name}", duration: 4.5f);
	}

	public void OnDisabled(Player player, bool playerDying = false) {
		// Intentionally keeping the effect predetermined until the round ends.
		if (player.IsDestroyed) {
			_playersWithTheirNextEffect.Remove(player);
		}
	}

	public void OnRoundStarting() {
		_playersWithTheirNextEffect.Clear();
	}

	public static bool WasThisPillPredetermined(Player player, [NotNullWhen(true)] out IPillEffect? predeterminedEffect) {
		return _playersWithTheirNextEffect.Remove(player, out predeterminedEffect);
	}
}

internal sealed class DisplayNextPillConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 95;
}
