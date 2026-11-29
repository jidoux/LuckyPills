using InventorySystem.Items.Firearms.Modules;

namespace LuckyPills.Effects;

internal sealed class OpCom45(OpCom45Config config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've been given an OP COM-45";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool | EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		// Intentionally no-ops if its given from the "every effect" after the player already has 8 items due to
		// other items from that effect.
		Item? item = player.AddItem(ItemType.GunCom45);

		if (item is FirearmItem firearm && firearm.Base.TryGetModule<MagazineModule>(out MagazineModule? magazine)) {
			magazine.ServerSetInstanceAmmo(firearm.Serial, 1000);
		}
	}
}

internal sealed class OpCom45Config {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 30; // Keeping this at a similar rarity to the BecomeABomb because its just so crazy strong.
}
