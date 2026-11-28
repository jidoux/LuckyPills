namespace LuckyPills.Effects;

internal sealed class ShootBalls(ShootBallsConfig config) : IPillEffect {
	private static readonly Dictionary<Player, ItemType> _playersWithItemTypeToShoot = [];

	public bool IsEnabled(Player player) => config.IsEnabled && player.Team != PlayerRoles.Team.SCPs && !_playersWithItemTypeToShoot.ContainsKey(player);
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		ItemType itemType = ItemType.SCP018;
		string hintText = "Until you die your guns will also shoot out balls";
		if (FiftyPercentChance()) {
			itemType = ItemType.GrenadeHE;
			hintText = "Until you die your guns will also shoot out grenades";
		}
		player.SendHint(hintText);
		_playersWithItemTypeToShoot.Add(player, itemType);
	}

	public void OnDisabled(Player player) {
		_playersWithItemTypeToShoot.Remove(player);
	}

	public void OnRoundStarting() {
		_playersWithItemTypeToShoot.Clear();
	}

	public static void ShouldPlayerShootBallsBehavior(Player player, FirearmItem firearm) {
		if (!_playersWithItemTypeToShoot.TryGetValue(player, out ItemType itemTypeToShoot) || firearm.Type == ItemType.ParticleDisruptor) {
			return;
		}

		float arbitraryForce = 1.5f;
		SpawnThrownExplosive(player.ReferenceHub, itemTypeToShoot, forceMultiplier: arbitraryForce);
	}
}

internal sealed class ShootBallsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 30;
}
