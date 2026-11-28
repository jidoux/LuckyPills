namespace LuckyPills.Effects;

internal sealed class DuplicateInventory(DuplicateInventoryConfig config) : IPillEffect {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled) {
			return false;
		}

		byte count = 0;
		foreach (Item item in player.Items) {
			count++;
			if (count > 4) {
				return true;
			}
		}
		return false;
	}
	public string DisplayText { get; } = "Your inventory has been duplicated";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		foreach (Item item in player.Items) {
			player.SpawnItemBelow(item.Type);
		}
	}
}

internal sealed class DuplicateInventoryConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 95;
}
