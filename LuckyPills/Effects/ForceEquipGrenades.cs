namespace LuckyPills.Effects;

internal sealed class ForceEquipGrenades(ForceEquipGrenadesConfig config) : IPillEffect {
	private static readonly HashSet<Player> _allGrenadePeriodicReceivers = [];

	public bool IsEnabled(Player player) => !_allGrenadePeriodicReceivers.Contains(player) && config.IsEnabled;
	public string DisplayText { get; } = "You will receive a grenade every 5 seconds.";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		if (_allGrenadePeriodicReceivers.Add(player)) {
			Timing.RunCoroutine(GiveGrenades(player, config.Interval));
		}
		else {
			Logger.Error("Error with ForceEquipGrenades: player is already in the _allGrenadePeriodicReceivers set.");
		}
	}

	// Called when player dies or whatever, so its reasonable to do this even though its technically infinite.
	public void OnDisabled(Player player) {
		_allGrenadePeriodicReceivers.Remove(player);
	}

	public void OnRoundStarting() {
		_allGrenadePeriodicReceivers.Clear();
	}

	// lower and upper bound need to be a float because I want inclusive range checks.
	private static IEnumerator<float> GiveGrenades(Player player, int interval) {
		// Stop it if player dies, or the HashSet doesn't have player. The HashSet gets the player
		// removed if the player dies, escapes, or round ends.
		while (_allGrenadePeriodicReceivers.Contains(player)) {
			if (player.CurrentItem is null) {
				player.ForceEquip(ItemType.GrenadeHE);
			}
			else {
				// Intentionally not checking if the inventory is full to drop it on the ground instead since that
				// seems a tad too crazy tbh lol
				player.AddItem(ItemType.GrenadeHE);
			}
			yield return Timing.WaitForSeconds(interval);
		}
		_allGrenadePeriodicReceivers.Remove(player); // I think its unnecessary, but its defensive.
	}
}

internal sealed class ForceEquipGrenadesConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 50;
	public int Interval { get; set; } = 5;
}
