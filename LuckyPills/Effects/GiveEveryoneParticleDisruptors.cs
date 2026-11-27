using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class GiveEveryoneParticleDisruptors(GiveEveryoneParticleDisruptorsConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've given every player a particle disruptor";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		ItemType itemTypeToGive = ItemType.ParticleDisruptor;
		foreach (Player anyPlayerInMap in GetAllPlayers().Where(x => x.IsAlive && x.Team != Team.SCPs)) {
			if (anyPlayerInMap.IsInventoryFull) {
				anyPlayerInMap.SpawnItemBelow(itemTypeToGive);
			}
			else {
				anyPlayerInMap.ForceEquip(itemTypeToGive);
			}
			if (anyPlayerInMap != player) {
				anyPlayerInMap.SendHint("You've been given a particle disruptor by someone else's Painkillers", duration: 4);
			}
		}
	}
}

internal sealed class GiveEveryoneParticleDisruptorsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 20; // TODO ensure this rate is fine.
}
