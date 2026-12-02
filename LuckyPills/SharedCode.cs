using Hazards;
using InventorySystem;
using InventorySystem.Items;
using InventorySystem.Items.Pickups;
using InventorySystem.Items.ThrowableProjectiles;
using Mirror;
using PlayerRoles;
using PlayerRoles.PlayableScps.Scp079;
using RelativePositioning;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using ThrowableItem = InventorySystem.Items.ThrowableProjectiles.ThrowableItem;

namespace LuckyPills;

/// <summary>
/// Just a dump of any shared helper methods...
/// </summary>
internal static class SharedCode {

	/// <summary>
	/// Generally should just pass in the player.position - will spawn an active Scp244 of random type.
	/// </summary>
	public static void SpawnScp244(Vector3 positionToSpawnIt, Quaternion? rotationInput = null, Vector3? scaleInput = null) {
		Quaternion rotation = rotationInput ?? Quaternion.identity;
		Vector3 scale = scaleInput ?? DefaultPlayerScale;

		ItemType itemType = ItemType.SCP244a;
		if (FiftyPercentChance()) {
			itemType = ItemType.SCP244b;
		}

		Scp244Pickup? pickup = (Scp244Pickup?)Pickup.Create(type: itemType, position: positionToSpawnIt, rotation: rotation, scale: scale);
		pickup?.State = InventorySystem.Items.Usables.Scp244.Scp244State.Active;
	}

	public static IEnumerator<float> RunGrenadeVomit(Player player, float duration, float grenadesPerSecond, ItemType itemType) {
		float delayTime = 1f / grenadesPerSecond;
		for (int i = 0; i < duration * grenadesPerSecond; i++) {
			if (player.IsDestroyed || !player.IsAlive) {
				yield break;
			}

			SpawnThrownExplosive(player.ReferenceHub, itemType);
			yield return Timing.WaitForSeconds(delayTime);
		}
	}

	public static void SpawnThrownExplosive(ReferenceHub thrower, ItemType grenadeType, float forceMultiplier = 1f, float upwardMultiplier = 1f) {
		if (!InventoryItemLoader.TryGetItem(grenadeType, out ThrowableItem grenadeTemplate)) {
			Logger.Error($"Failed to get the following grenade type (for spawning thrown explosive): {grenadeType}");
			return;
		}
		float forceAmount = grenadeTemplate.FullThrowSettings.StartVelocity * forceMultiplier;
		float upwardFactor = grenadeTemplate.FullThrowSettings.UpwardsFactor * upwardMultiplier;
		Vector3 startTorque = grenadeTemplate.FullThrowSettings.StartTorque;
		Vector3 startVel = ThrowableNetworkHandler.GetLimitedVelocity(Vector3.zero);

		ThrownProjectile thrownProjectile = UnityEngine.Object.Instantiate(grenadeTemplate.Projectile, thrower.PlayerCameraReference.position, thrower.PlayerCameraReference.rotation);
		PickupSyncInfo info = new() {
			ItemId = grenadeType,
			Locked = true,
		};
		thrownProjectile.Info = info;
		thrownProjectile.PreviousOwner = new Footprinting.Footprint(thrower);
		NetworkServer.Spawn(thrownProjectile.gameObject, ownerConnection: null);
		if (thrownProjectile.TryGetComponent<Rigidbody>(out Rigidbody rb)) {
			float d = 1f - Mathf.Abs(Vector3.Dot(thrower.PlayerCameraReference.forward, Vector3.up));
			Vector3 forward = thrower.PlayerCameraReference.forward;
			Vector3 a = thrower.PlayerCameraReference.up * upwardFactor;
			Vector3 a2 = forward + a * d;
			rb.centerOfMass = Vector3.zero;
			rb.angularVelocity = startTorque;
			rb.linearVelocity = startVel + a2 * forceAmount;
		}
		thrownProjectile.ServerActivate();
	}

	public static void EnablePillEffect(IPillEffect effect, Player player, int duration) {
		effect.OnEnabled(player, duration);
		Timing.CallDelayed(duration, () => effect.OnDisabled(player));
	}

	public static bool TryGetScp079TierManager(PlayerRoleBase playerRoleBase, [NotNullWhen(true)] out Scp079TierManager? scp079TierManager) {
		if (playerRoleBase is Scp079Role scp079Role && scp079Role.SubroutineModule.TryGetSubroutine<Scp079TierManager>(out Scp079TierManager? tierManager) && tierManager is not null) {
			scp079TierManager = tierManager;
			return true;
		}
		scp079TierManager = null;
		return false;
	}

	/// <summary>
	/// Sets SCP-079's exp and levels it accordingly, whereas just increasing the exp by 1000 or whatever will
	/// just make it level 2. May not work in the future if SCP-079 leveling thresholds change.
	/// </summary>
	public static void SetScp079ExpLevel(Scp079TierManager scp079TierManager, int expToSetTo) {
		if (expToSetTo > 80) {
			scp079TierManager.TotalExp += 80;
			expToSetTo -= 80;
		}
		if (expToSetTo > 130) {
			scp079TierManager.TotalExp += 130;
			expToSetTo -= 130;
		}
		if (expToSetTo > 250) {
			scp079TierManager.TotalExp += 250;
			expToSetTo -= 250;
		}
		if (expToSetTo > 500) {
			scp079TierManager.TotalExp += 500;
			expToSetTo -= 500;
		}
		scp079TierManager.TotalExp += expToSetTo;
	}

	public static T? GetPrefab<T>() {
		foreach (GameObject prefab in NetworkClient.prefabs.Values) {
			if (!prefab.TryGetComponent(out T prefabToReturn)) {
				continue;
			}

			return prefabToReturn;
		}

		return default;
	}

	public static void SpawnTantrum(Vector3 position) {
		TantrumEnvironmentalHazard? tantrum = UnityEngine.Object.Instantiate(GetPrefab<TantrumEnvironmentalHazard>());
		if (tantrum is null) {
			Logger.Error("Failed to instantiate Tantrum hazard for Tantrum pill effect... something changed?? Idk. Cancelling...");
			return;
		}
		tantrum.SynchronizedPosition = new RelativePosition(position);

		NetworkServer.Spawn(tantrum.gameObject);
	}

	public static Item? ForceEquip(this Player? player, ItemType itemType, ItemAddReason itemAddReason = ItemAddReason.AdminCommand) {
		if (player is null || player.IsDestroyed) {
			return null;
		}
		Item? item = player.AddItem(itemType, itemAddReason);
		if (item is not null) {
			player.CurrentItem = item;
		}
		return item;
	}

	public static bool IsInTeam(this Player player, params Team[] teams) => teams.Any(team => team == player.Team);

	public static bool IsInNonScpTeam(this Player player) {
		return player.Team == Team.ClassD ||
			player.Team == Team.ChaosInsurgency ||
			player.Team == Team.FoundationForces ||
			player.Team == Team.Scientists;
	}

	public static List<Player> GetAllPlayers() {
		List<Player> allPlayers = new(8);
		foreach (Player currPlayer in Player.ReadyList) {
			if (!currPlayer.IsDummy && !currPlayer.IsOverwatchEnabled && !currPlayer.IsDestroyed) {
				allPlayers.Add(currPlayer);
			}
		}
		return allPlayers;
	}

	public static void BlowUp(this Player player) {
		ExplosiveGrenadeProjectile.SpawnActive(player.Position, ItemType.GrenadeHE, owner: player, timeOverride: 0f);
	}

	/// <summary>
	/// I needed this to spawn a loaded gun below a player.
	/// </summary>
	/// <param name="player"></param>
	/// <param name="itemType"></param>
	public static void SpawnItemBelow(this Player player, ItemType itemType) {
		if (ReferenceHub.TryGetHostHub(out ReferenceHub? hostHub)) {
			ItemBase? item = hostHub.inventory.ServerAddItem(itemType, ItemAddReason.AdminCommand);
			if (item is null) {
				Logger.Warn("HostHub was found but the item could not be added to HostHub inventory");
				return;
			}
			ItemPickupBase? pickup = item.ServerDropItem(spawn: false);
			if (pickup is null) {
				Logger.Warn("HostHub was found but the pickup was null");
				return;
			}
			pickup.transform.position = player.Position;
			NetworkServer.Spawn(pickup.gameObject);
		}
	}

	public static void SpawnAmmoBelow(this Player player, ItemType ammoType, ushort quantity) {
		Pickup? pickup = Pickup.Create(ammoType, player.Position);
		if (pickup is AmmoPickup ammoPickup) {
			ammoPickup.Ammo = quantity;
		}
	}

	public static readonly Vector3 DefaultPlayerGravity = new(0f, -19.6f, 0f);
	public static readonly Vector3 DefaultPlayerScale = Vector3.one;
	/// <summary>
	/// I noticed an issue where someone had low gravity AND was small, where they got stuck somewhere, so I want to
	/// prevent that combination.
	/// </summary>
	public static bool HasDefaultScaleAndGravity(this Player player) {
		return player.Gravity == DefaultPlayerGravity && player.Scale == DefaultPlayerScale;
	}

	public static bool IsFarAway(Vector3? position1, Vector3? position2, float distance = 40f) {
		return position1.HasValue && position2.HasValue && Vector3.Distance(position1.Value, position2.Value) > distance;
	}

	public static IEnumerator<float> CheckFalling(Player player) {
		while (!player.IsDestroyed && player.IsAlive) {
			yield return Timing.WaitForSeconds(30f);

			if (player.IsAlive && !player.IsNoclipEnabled && player.Position.y <= -1000f) {
				Logger.Info($"CheckFalling: Player fell out of the map at position: {player.Position.ToPreciseString()}. Killing.");
				player.IsGodModeEnabled = false; // Just in case
				player.Kill("You fell too far into the abyss.");
				yield break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool FiftyPercentChance() {
		return Random.Range(0, 2) == 1;
	}

	public static string AddDurationToHintText(string displayText, float duration) =>
		displayText.Replace("{duration}", ((int)Math.Floor(duration)).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);

	public static void LogCallIfDebug([System.Runtime.CompilerServices.CallerMemberName] string callerMethod = "") {
#if !DEBUG
		if (!Plugin.Singleton.Config.Debug) {
			return;
		}
#endif
		switch (callerMethod) {
			// I don't want to log the OnPlayerUsedRadio since its spamming my logs for some reason; idk why its getting invoked so frequently.
			case "OnPlayerUsedRadio":
				break;
			default:
				Logger.Debug(callerMethod + " was just called");
				break;
		}
	}
}
