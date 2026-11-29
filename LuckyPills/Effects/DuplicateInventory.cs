namespace LuckyPills.Effects;

internal sealed class DuplicateInventory(DuplicateInventoryConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled || player.Inventory.UserInventory.Items.Count < 5) {
			return false;
		}
		return true;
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
