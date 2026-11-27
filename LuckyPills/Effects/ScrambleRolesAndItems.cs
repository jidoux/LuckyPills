using CustomPlayerEffects;
using InventorySystem;
using PlayerRoles;
using PlayerRoles.PlayableScps.Scp079;

namespace LuckyPills.Effects;

internal sealed class ScrambleRolesAndItems(ScrambleRolesAndItemsConfig config) : IPillEffect, IDebugPickPills {
	public bool IsEnabled(Player player) {
		if (!config.IsEnabled) {
			return false;
		}
		byte counter = 0;
		foreach (Player currPlayer in GetAllPlayers()) {
			if (currPlayer.IsAlive) {
				counter++;
			}
			if (counter > 1) {
				return true;
			}
		}
		return false;
	}
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		PreviousPlayer prevPlayer = new(
			player.Items.Select(x => x.Base.ItemTypeId).ToArray(),
			new Dictionary<ItemType, ushort>(player.Ammo),
			player.Role,
			player.Health,
			player.Position,
			player.Rotation,
			player.LookRotation,
			player.Scale,
			player.Gravity,
			Scp079ExpTotal: null,
			IsInPocketDimension: player.HasEffect<PocketCorroding>()
		);
		PreviousPlayer nextPrevPlayer;
		Player currPlayer;
		Player[] playerArray = GetAllPlayers().Where(x => x.IsAlive && x != player).ToArray();
		for (int i = 0; i < playerArray.Length; i++) {
			// The strategy is to cache the prevPlayer/firstPlayer and do operations on currPlayer.
			// then at the very end, do operations on player itself on the very last player.
			currPlayer = playerArray[i];

			nextPrevPlayer = new(
				currPlayer.Items.Select(x => x.Base.ItemTypeId).ToArray(),
				new Dictionary<ItemType, ushort>(currPlayer.Ammo),
				currPlayer.Role,
				currPlayer.Health,
				currPlayer.Position,
				currPlayer.Rotation,
				currPlayer.LookRotation,
				currPlayer.Scale,
				currPlayer.Gravity,
				Scp079ExpTotal: TryGetScp079TierManager(currPlayer.RoleBase, out Scp079TierManager? tierManager) ? tierManager?.TotalExp : null,
				IsInPocketDimension: currPlayer.HasEffect<PocketCorroding>()
			);
			SetPlayerState(currPlayer, prevPlayer);
			prevPlayer = nextPrevPlayer;
		}
		// Now doing the very last case which is the current player.
		SetPlayerState(player, prevPlayer);
	}

	private static void SetPlayerState(Player currPlayer, PreviousPlayer prevPlayer) {
		currPlayer.SetRole(prevPlayer.Role, RoleChangeReason.RemoteAdmin, RoleSpawnFlags.None);
		Timing.CallDelayed(Timing.WaitForOneFrame, () => {
			currPlayer.ClearInventory(clearAmmo: true, clearItems: true);
			currPlayer.Health = prevPlayer.Health;
			if (prevPlayer.IsInPocketDimension) {
				currPlayer.EnableEffect<PocketCorroding>();
			}
			currPlayer.Position = prevPlayer.Position;
			currPlayer.Rotation = prevPlayer.Rotation;
			currPlayer.LookRotation = prevPlayer.LookRotation;
			currPlayer.Scale = prevPlayer.Scale;
			currPlayer.Gravity = prevPlayer.Gravity;
			// Note: I tested with SCP079 and seemed like everything just did nothing, but appeared to work.
			if (prevPlayer.Scp079ExpTotal is not null && TryGetScp079TierManager(currPlayer.RoleBase, out Scp079TierManager? currTierManager)) {
				SetScp079ExpLevel(currTierManager, prevPlayer.Scp079ExpTotal.Value);
			}
			foreach (KeyValuePair<ItemType, ushort> ammo in prevPlayer.AllAmmo) {
				currPlayer.Inventory.ServerAddAmmo(ammo.Key, ammo.Value);
			}
			// I think need to add the items after ammo so that it can handle oversized item additions.
			foreach (ItemType item in prevPlayer.AllItems) {
				currPlayer.AddItem(item, InventorySystem.Items.ItemAddReason.AdminCommand);
			}
			currPlayer.SendHint("You wake up from a dream... maybe this is who you've always been...?", duration: 4);
		});
	}

	/// <summary>
	/// I'd think this will work as a "player deep copy" mechanism since the overriden properties of the player
	/// that populated this object are simply overridden.
	/// </summary>
	/// <remarks>
	/// Could add HumeShield, ArtificialHealth, StaminaRemaining, ActiveEffects, MaxHealth, etc... The ArtificialHealth is
	/// given by Adrenaline for example, and I noticed just copying the value didn't copy over the natural drain
	/// that should accompany it. I removed HumeShield preemptively for fear of same situation. I remove ActiveEffects
	/// just because I couldn't get it to work for some reason... not really sure why.
	/// </remarks>
	private sealed record PreviousPlayer(
		ItemType[] AllItems,
		Dictionary<ItemType, ushort> AllAmmo,
		RoleTypeId Role,
		float Health,
		Vector3 Position,
		Quaternion Rotation,
		Vector2 LookRotation,
		Vector3 Scale,
		Vector3 Gravity,
		int? Scp079ExpTotal,
		bool IsInPocketDimension
	);
}

internal sealed class ScrambleRolesAndItemsConfig {
	public bool IsEnabled { get; set; } = true;
	// My friends felt like it was not really great to lose all your items and progress in your current life... so I'll just
	// default this to be extremely rare, so that its genuinely crazy when it happens.
	public ushort RarityWeight { get; set; } = 1;
}
