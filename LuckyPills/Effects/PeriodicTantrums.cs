namespace LuckyPills.Effects;

internal sealed class PeriodicTantrums(PeriodicTantrumsConfig config) : IPillEffect {
	private static readonly HashSet<Player> _allTantrumPeriodicSpawns = [];

	public bool IsEnabled(Player player) => !_allTantrumPeriodicSpawns.Contains(player) && config.IsEnabled;
	public string DisplayText { get; } = "Your stomach begins to quake...";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		if (_allTantrumPeriodicSpawns.Add(player)) {
			Timing.RunCoroutine(SpawnTantrums(player, config.IntervalLowerBound, config.IntervalUpperBound));
		}
		else {
			Logger.Error("Error with PeriodicTantrums: player is already in the _allTantrumPeriodicSpawns set.");
		}
	}

	// Called when player dies or whatever, so its reasonable to do this even though its technically infinite.
	public void OnDisabled(Player player, bool playerDying = false) {
		_allTantrumPeriodicSpawns.Remove(player);
	}

	public void OnRoundStarting() {
		_allTantrumPeriodicSpawns.Clear();
	}

	// lower and upper bound need to be a float because I want inclusive range checks.
	private static IEnumerator<float> SpawnTantrums(Player player, float intervalLowBound, float intervalUpperBound) {
		yield return Timing.WaitForSeconds(Random.Range(intervalLowBound, intervalUpperBound));
		// Stop it if player dies, or the HashSet doesn't have player. The HashSet gets the player
		// removed if the player dies, escapes, or round ends.
		while (_allTantrumPeriodicSpawns.Contains(player)) {
			SpawnTantrum(player.Position);
			yield return Timing.WaitForSeconds(Random.Range(intervalLowBound, intervalUpperBound));
		}
		_allTantrumPeriodicSpawns.Remove(player); // I think its unnecessary, but its defensive.
	}
}

internal sealed class PeriodicTantrumsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 55;
	public int IntervalLowerBound { get; set; } = 30;
	public int IntervalUpperBound { get; set; } = 90;
}
