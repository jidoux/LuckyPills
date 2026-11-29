using InventorySystem.Items.MicroHID.Modules;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using Mirror;

namespace LuckyPills.Effects;

internal sealed class FiringMicro(FiringMicroConfig config) : IPillEffect {
	private static readonly Dictionary<Player, MicroHIDItem> _playersWithTheirMicros = [];
	private static bool _subscribedToNecessaryEvents;

	public bool IsEnabled(Player player) => config.IsEnabled && !_playersWithTheirMicros.ContainsKey(player);
	public string DisplayText { get; } = "You're gonna be firing a micro now";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None; // Idk, could be valid for GoodEffectPool idk.

	public void OnEnabled(Player player, int duration) {
		Item? newItem = player.AddItem(ItemType.MicroHID);
		if (newItem is not MicroHIDItem micro) {
			Logger.Warn("Could not add the micro to the player with FiringMicro pill effect; aborting pill.");
			return;
		}

		// Select it before registering, so our own item-change block doesn't stop it
		player.CurrentItem = micro;

		_playersWithTheirMicros.Add(player, micro);
		bool runLightAttack = true; // This is the micro "light attack"
		if (Random.Range(0, 101) < config.PercentChanceToUseTheStrongAttack) {
			runLightAttack = false; // smaller chance to do the micro "strong attack"
		}
		Timing.RunCoroutine(Run(player, runLightAttack));
	}

	public void OnRoundStarting() {
		_playersWithTheirMicros.Clear();
		SetupSpecializedEventsHandlers();
	}

	private static IEnumerator<float> Run(Player player, bool runLightAttack) {
		while (true) {
			if (!_playersWithTheirMicros.TryGetValue(player, out MicroHIDItem micro)) {
				yield break;
			}

			// In this scenario we need to stop firing since player somehow died, disconnect, or micro was forcibly-removed.
			if (player.IsDestroyed || !player.IsAlive || micro.Base == null) {
				_playersWithTheirMicros.Remove(player);
				micro.Phase = MicroHidPhase.Standby;
				yield break;
			}

			if (micro.Energy <= 0f) {
				_playersWithTheirMicros.Remove(player);
				player.DropItem(micro);
				yield break;
			}

			// Making sure we're never winding down. Unsure if this is actually needed.
			if (micro.Phase == MicroHidPhase.WindingDown) {
				micro.Phase = MicroHidPhase.WindingUp;
			}

			if (runLightAttack) {
				// Forcing the player to hold left click
				micro.BaseInputSyncModule.ServerProcessCmd(new NetworkReader(new ArraySegment<byte>([1])));
			}
			else {
				// Forcing the player to hold right click until the micro is ready, then hold both mouse buttons.
				micro.BaseInputSyncModule.ServerProcessCmd(new NetworkReader(new ArraySegment<byte>([(byte)(micro.Phase == MicroHidPhase.Standby ? 2 : 3)])));
			}
			yield return Timing.WaitForOneFrame;
		}
	}

	// Yeah honestly not sure if things like server restarts or config reloads mess this up, so I'm just handling them
	// both and calling it a day lol.
	public static void SetupSpecializedEventsHandlers() {
		if (_subscribedToNecessaryEvents) {
			PlayerEvents.DroppingItem -= OnDroppingItem;
			PlayerEvents.ChangingItem -= OnChangingItem;
		}
		else {
			_subscribedToNecessaryEvents = true;
		}

		PlayerEvents.DroppingItem += OnDroppingItem;
		PlayerEvents.ChangingItem += OnChangingItem;
	}

	private static void OnDroppingItem(PlayerDroppingItemEventArgs ev) {
		if (_playersWithTheirMicros.TryGetValue(ev.Player, out MicroHIDItem micro) && ev.Player.IsAlive && ev.Item.Serial == micro.Serial) {
			ev.IsAllowed = false;
		}
	}

	private static void OnChangingItem(PlayerChangingItemEventArgs ev) {
		if (_playersWithTheirMicros.ContainsKey(ev.Player)) {
			ev.IsAllowed = false;
		}
	}
}

internal sealed class FiringMicroConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 30; // Strong effect akin to BecomeABomb, so making it as rare as that one.
	public byte PercentChanceToUseTheStrongAttack { get; set; } = 25;
}
