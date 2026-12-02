namespace LuckyPills.Effects;

internal sealed class ReplenishingGrenades(ReplenishingGrenadesConfig config) : IPillEffect, IDebugPickPills {
	private static readonly HashSet<Player> _allGrenadeReceivers = [];

	public bool IsEnabled(Player player) => !_allGrenadeReceivers.Contains(player) && config.IsEnabled;
	public string DisplayText { get; } = "Every grenade you throw will replace itself";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		if (_allGrenadeReceivers.Add(player)) {
			player.ForceEquip(ItemType.GrenadeHE);
		}
		else {
			Logger.Error("Error with ReplenishingGrenades: player is already in the _allGrenadeReceivers set.");
		}
	}

	// Called when player dies or whatever, so its reasonable to do this even though its technically infinite.
	public void OnDisabled(Player player, bool playerDying = false) {
		_allGrenadeReceivers.Remove(player);
	}

	public void OnRoundStarting() {
		_allGrenadeReceivers.Clear();
	}

	public static void PlayerThrewProjectileShouldGiveAnother(Player player) {
		if (_allGrenadeReceivers.Contains(player)) {
			Timing.RunCoroutine(GiveAfterThrow(player));
		}
	}

	private static IEnumerator<float> GiveAfterThrow(Player player) {
		ushort numAttempts = 0;
		do {
			if (player.CurrentItem is null) {
				player.ForceEquip(ItemType.GrenadeHE);
				yield break;
			}
			numAttempts++;
			yield return Timing.WaitForOneFrame;
			// Seems to take around 44 frames to throw the grenade, so.
		} while (numAttempts < 240 && !player.IsDestroyed && player.IsAlive && _allGrenadeReceivers.Contains(player));
	}
}

internal sealed class ReplenishingGrenadesConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 40;
}
