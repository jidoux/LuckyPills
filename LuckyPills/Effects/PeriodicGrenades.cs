namespace LuckyPills.Effects;

internal sealed class PeriodicGrenades(PeriodicGrenadesConfig config) : IPillEffect {
	private static readonly HashSet<Player> _allGrenadePeriodicSpawns = [];

	public bool IsEnabled(Player player) => !_allGrenadePeriodicSpawns.Contains(player) && config.IsEnabled;
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		if (_allGrenadePeriodicSpawns.Add(player)) {
			float roll = Random.value;
			ItemType itemTypeToUse;
			if (roll < 0.7) {
				itemTypeToUse = ItemType.GrenadeHE;
				player.SendHint("You will uncontrollably spew out grenades...");
			}
			else if (roll < 0.85) {
				itemTypeToUse = ItemType.SCP018;
				player.SendHint("You will uncontrollably spew out balls...");
			}
			else if (roll < 0.95) {
				itemTypeToUse = ItemType.GrenadeFlash;
				player.SendHint("You will uncontrollably spew out flash bangs...");
			}
			else {
				itemTypeToUse = ItemType.SCP2176;
				player.SendHint("You will uncontrollably spew out light bulbs...");
			}

			Timing.RunCoroutine(SpawnGrenades(player, itemTypeToUse, config.IntervalLowerBound, config.IntervalUpperBound));
		}
		else {
			Logger.Error("Error with PeriodicGrenades: player is already in the _allGrenadePeriodicSpawns set.");
		}
	}

	// Called when player dies or whatever, so its reasonable to do this even though its technically infinite.
	public void OnDisabled(Player player, bool playerDying = false) {
		_allGrenadePeriodicSpawns.Remove(player);
	}

	public void OnRoundStarting() {
		_allGrenadePeriodicSpawns.Clear();
	}

	// lower and upper bound need to be a float because I want inclusive range checks.
	private static IEnumerator<float> SpawnGrenades(Player player, ItemType itemType, float intervalLowBound, float intervalUpperBound) {
		yield return Timing.WaitForSeconds(Random.Range(intervalLowBound, intervalUpperBound));
		// Stop it if player dies, or the HashSet doesn't have player. The HashSet gets the player
		// removed if the player dies, escapes, or round ends.
		while (_allGrenadePeriodicSpawns.Contains(player)) {
			SpawnThrownExplosive(player.ReferenceHub, itemType);
			yield return Timing.WaitForSeconds(Random.Range(intervalLowBound, intervalUpperBound));
		}
		_allGrenadePeriodicSpawns.Remove(player); // I think its unnecessary, but its defensive.
	}
}

internal sealed class PeriodicGrenadesConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 100;
	public int IntervalLowerBound { get; set; } = 4;
	public int IntervalUpperBound { get; set; } = 25;
}
