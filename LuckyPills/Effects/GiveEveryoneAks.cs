using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class GiveEveryoneAks(GiveEveryoneAksConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've given every player an AK";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll;

	public void OnEnabled(Player player, int duration) {
		ItemType itemTypeToGive = ItemType.GunAK;
		foreach (Player anyPlayerInMap in GetAllPlayers().Where(x => x.IsAlive && x.Team != Team.SCPs)) {
			if (anyPlayerInMap.IsInventoryFull) {
				anyPlayerInMap.SpawnItemBelow(itemTypeToGive);
			}
			else {
				anyPlayerInMap.ForceEquip(itemTypeToGive);
			}
			if (anyPlayerInMap != player) {
				anyPlayerInMap.SendHint("You've been given an AK by someone else's Painkillers", duration: 4);
			}
		}
	}
}

internal sealed class GiveEveryoneAksConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 80;
}
