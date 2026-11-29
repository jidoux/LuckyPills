using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class GiveEveryonePills(GiveEveryonePillsConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		ItemType itemTypeToGive = ItemType.Painkillers;
		string msgForOthers = "You've been given Painkillers by someone else's Painkillers";
		string msgForPillTaker = "You've given every player Painkillers";
		if (Random.value <= 0.05f) {
			itemTypeToGive = ItemType.GrenadeHE;
			msgForOthers = "You've been given a grenade by someone else's Painkillers";
			msgForPillTaker = "You've given every player a grenade";
		}
		if (Random.value <= 0.05f) {
			itemTypeToGive = ItemType.SCP018;
			msgForOthers = "You've been given a ball by someone else's Painkillers";
			msgForPillTaker = "You've given every player a ball";
		}

		player.SendHint(msgForPillTaker);

		Func<Player, bool> predicate = config.GiveToScpsAlso
			? (x => x.IsAlive && x.Role != RoleTypeId.Scp079)
			: (x => x.IsAlive && x.Team != Team.SCPs);
		foreach (Player anyPlayerInMap in GetAllPlayers().Where(predicate)) {
			if (anyPlayerInMap.IsInventoryFull) {
				Pickup.Create(itemTypeToGive, player.Position);
			}
			else {
				anyPlayerInMap.ForceEquip(itemTypeToGive);
			}
			if (anyPlayerInMap != player) {
				anyPlayerInMap.SendHint(msgForOthers, duration: 4);
			}
		}
	}
}

internal sealed class GiveEveryonePillsConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 50;
	public bool GiveToScpsAlso { get; set; } = true;
}
