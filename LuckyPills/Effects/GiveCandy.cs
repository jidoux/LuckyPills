using InventorySystem.Items.Usables.Scp330;

namespace LuckyPills.Effects;

internal sealed class GiveCandy(GiveCandyConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.CandidateForGiveAll | EffectCapabilities.EveryGoodEffect | EffectCapabilities.GoodEffectPool;

	public void OnEnabled(Player player, int duration) {
		if (Random.Range(0, 101) < config.PercentChanceToGiveTheCandyToEveryone) {
			// Lets give the candy to everyone then.
			foreach (Player anyPlayerInMap in GetAllPlayers()) {
				if (anyPlayerInMap.IsAlive && anyPlayerInMap.Team != PlayerRoles.Team.SCPs) {
					AddCandiesToPlayerInventory(anyPlayerInMap, config.NumCandiesToGive);
					if (anyPlayerInMap != player) {
						anyPlayerInMap.SendHint("You've been given some candy by someone else's Painkillers", duration: 4);
					}
				}
			}
			player.SendHint("You've given everyone some candy", duration: 4);
		}
		else {
			AddCandiesToPlayerInventory(player, config.NumCandiesToGive);
			player.SendHint("You've received some candy");
		}
	}

	private static void AddCandiesToPlayerInventory(Player player, int numCandiesToGive) {
		// In the case where the player already has candy.
		if (Scp330Bag.TryGetBag(player.ReferenceHub, out Scp330Bag bag)) {
			if (bag.Candies.Count >= 6) {
				SpawnCandyBagBelow(player.Position, numCandiesToGive);
			}
			else {
				for (int i = 0; i < numCandiesToGive; i++) {
					if (bag.Candies.Count >= 6) {
						break;
					}
					bag.Candies.Add(Scp330Candies.GetRandom());
				}
			}

			bag.ServerRefreshBag();
			return;
		}

		// The typical case where player has no candy.
		if (player.IsInventoryFull) {
			SpawnCandyBagBelow(player.Position, numCandiesToGive);
		}
		else {
			Item? item = player.AddItem(ItemType.SCP330);
			if (item?.Base is not Scp330Bag newBag) {
				Logger.Warn("Could not add the candy bag to the player for GiveCandy effect - somehow it was not Scp330Bag");
				return;
			}

			newBag.Candies.Clear();

			for (int i = 0; i < numCandiesToGive; i++) {
				newBag.Candies.Add(Scp330Candies.GetRandom());
			}

			newBag.ServerRefreshBag();
		}
	}

	private static void SpawnCandyBagBelow(Vector3 position, int numCandiesToGive) {
		Pickup? pickup = Pickup.Create(ItemType.SCP330, position, Quaternion.identity);
		if (pickup is not LabApi.Features.Wrappers.Scp330Pickup bag) {
			Logger.Warn("Could not spawn the candy bag below player for GiveCandy effect - pickup was either null or not Scp330Pickup");
			return;
		}

		bag.Candies.Clear();

		for (int i = 0; i < numCandiesToGive; i++) {
			bag.Candies.Add(Scp330Candies.GetRandom());
		}
		pickup.Spawn();
	}
}

internal sealed class GiveCandyConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 80;
	public byte NumCandiesToGive = 6;
	public byte PercentChanceToGiveTheCandyToEveryone { get; set; } = 15;
}
