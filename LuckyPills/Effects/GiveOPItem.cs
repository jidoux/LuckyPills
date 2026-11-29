namespace LuckyPills.Effects;

internal sealed class GiveOPItem(GiveOPItemConfig config) : IPillEffect {
	private static readonly ItemType[] _itemPool = [
			ItemType.MicroHID,
			ItemType.ParticleDisruptor,
			ItemType.Jailbird,
			ItemType.GunCom45,
		];

	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've been given an OP item";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		if (player.IsInventoryFull) { // Possible due to the every effect interaction which can give multiple items after taking away the pill.
			player.SpawnItemBelow(_itemPool.RandomItem());
		}
		else {
			player.ForceEquip(_itemPool.RandomItem());
		}
	}
}

internal sealed class GiveOPItemConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 90;
}
