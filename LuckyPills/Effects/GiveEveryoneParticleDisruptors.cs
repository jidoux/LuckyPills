using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class GiveEveryoneParticleDisruptors(GiveEveryoneParticleDisruptorsConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've given every player a particle disruptor";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		foreach (Player anyPlayerInMap in GetAllPlayers().Where(x => x.IsAlive && x.Team != Team.SCPs)) {
			if (anyPlayerInMap.IsInventoryFull) {
				// Yeah I have no clue how to spawn a loaded gun on the ground :)
				// TODO need to test this path cuz idk man
				Pickup.Create(ItemType.ParticleDisruptor, anyPlayerInMap.Position);
			}
			else {
				//This is my approach to ensure that it spawns with ammo and all that good stuff.
				//ItemBase item = anyPlayerInMap.Inventory.ServerAddItem(ItemType.ParticleDisruptor, ItemAddReason.AdminCommand);
				anyPlayerInMap.ForceEquip(ItemType.ParticleDisruptor);
			}
			if (anyPlayerInMap != player) {
				anyPlayerInMap.SendHint("You've been given a particle disruptor by someone else's Painkillers", duration: 4);
			}
		}
	}
}

internal sealed class GiveEveryoneParticleDisruptorsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 10;
}
