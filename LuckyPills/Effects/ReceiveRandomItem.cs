namespace LuckyPills.Effects;

internal sealed class ReceiveRandomItem(ReceiveRandomItemConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've been given a random item";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool;

	/// <summary>
	/// On 11/28/2026 I gave myself every item in the ItemType enum and the ones which actually worked were put here,
	/// with ammo and armor excluded. I also excluded candy because I didn't want to deal with any edge cases there.
	/// Last time I validated this, the enum value with the highest number was Scp021J.
	/// </summary>
	private static readonly ItemType[] _allowedItems = [
		ItemType.KeycardJanitor,
		ItemType.KeycardScientist,
		ItemType.KeycardResearchCoordinator,
		ItemType.KeycardZoneManager,
		ItemType.KeycardGuard,
		ItemType.KeycardMTFPrivate,
		ItemType.KeycardContainmentEngineer,
		ItemType.KeycardMTFOperative,
		ItemType.KeycardMTFCaptain,
		ItemType.KeycardFacilityManager,
		ItemType.KeycardChaosInsurgency,
		ItemType.KeycardO5,
		ItemType.Radio,
		ItemType.GunCOM15,
		ItemType.Medkit,
		ItemType.Flashlight,
		ItemType.MicroHID,
		ItemType.SCP500,
		ItemType.SCP207,
		ItemType.GunE11SR,
		ItemType.GunCrossvec,
		ItemType.GunFSP9,
		ItemType.GunLogicer,
		ItemType.GrenadeHE,
		ItemType.GrenadeFlash,
		ItemType.GunCOM18,
		ItemType.SCP018,
		ItemType.SCP268,
		ItemType.Adrenaline,
		ItemType.Painkillers,
		ItemType.Coin,
		ItemType.GunRevolver,
		ItemType.GunAK,
		ItemType.GunShotgun,
		ItemType.SCP2176,
		ItemType.SCP244a,
		ItemType.SCP244b,
		ItemType.SCP1853,
		ItemType.ParticleDisruptor,
		ItemType.GunCom45,
		ItemType.SCP1576,
		ItemType.Jailbird,
		ItemType.AntiSCP207,
		ItemType.GunFRMG0,
		ItemType.GunA7,
		ItemType.Lantern,
		ItemType.SCP1344,
		ItemType.SurfaceAccessPass,
		ItemType.GunSCP127,
		ItemType.SCP1509,
	];

	public void OnEnabled(Player player, int duration) {
		ItemType randomItemType = _allowedItems.RandomItem();
		if (player.IsInventoryFull) { // Possible due to the every effect interaction which can give multiple items after taking away the pill.
			player.SpawnItemBelow(randomItemType);
		}
		else {
			player.ForceEquip(randomItemType);
		}
	}
}

internal sealed class ReceiveRandomItemConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 90;
}
