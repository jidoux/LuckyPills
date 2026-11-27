using PlayerRoles;

namespace LuckyPills.Effects;

internal sealed class NextRoundSurfaceFight(NextRoundSurfaceFightConfig config) : IPillEffect {
	private static bool _nextRoundSurfaceFight = false;
	private static bool _thisRoundSurfaceFight = false;
	private static int _teamDeterminer = 0;

	// The Player.List count will work for 2 player lobbies (at least in my testing there was a 3rd npc or something... idk)
	public bool IsEnabled(Player player) => !IsSpecialEventHappeningNextRound &&
		!_nextRoundSurfaceFight && GetAllPlayers().Count > 2 && config.IsEnabled;
	public string DisplayText { get; } = "Something special will happen next round...";
	public ushort RarityWeight => config.RarityWeight;
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.None;

	public void OnEnabled(Player player, int duration) {
		IsSpecialEventHappeningNextRound = true;
		_nextRoundSurfaceFight = true;
	}

	public static void NextRoundSurfaceFightBehavior() {
		if (_thisRoundSurfaceFight) {
			LogCallIfDebug();

			RoleTypeId[] chaosRoles = [
				RoleTypeId.ChaosConscript,
				RoleTypeId.ChaosMarauder,
				RoleTypeId.ChaosRepressor,
				RoleTypeId.ChaosRifleman,
			];

			RoleTypeId[] mtfRoles = [
				RoleTypeId.NtfCaptain,
				RoleTypeId.NtfPrivate,
				RoleTypeId.NtfSergeant,
				RoleTypeId.NtfSpecialist,
			];

			Elevator.LockAll(); // Obviously pivotal
			foreach (Player currPlayer in Player.GetAll()) {
				if (_teamDeterminer % 2 == 0) {
					currPlayer.SetRole(chaosRoles.RandomItem(), RoleChangeReason.RemoteAdmin, RoleSpawnFlags.UseSpawnpoint);
				}
				else {
					currPlayer.SetRole(mtfRoles.RandomItem(), RoleChangeReason.RemoteAdmin, RoleSpawnFlags.UseSpawnpoint);
				}
				_teamDeterminer++;
				// Waiting 1 frame to avoid timing issues with SetRole, mostly defensive I just don't know.
				Timing.CallDelayed(Timing.WaitForOneFrame, () => {
					currPlayer.ClearInventory();
					for (int i = 0; i < 7; i++) {
						currPlayer.AddItem(ItemType.Jailbird);
					}
					currPlayer.ForceEquip(ItemType.Jailbird);
					currPlayer.SendHint("Someone's Painkillers from last round has caused a Chaos vs MTF surface fight", duration: 5f);
				});
			}
		}
	}

	public void OnRoundStarting() {
		if (_thisRoundSurfaceFight) {
			_thisRoundSurfaceFight = false;
			_nextRoundSurfaceFight = false;
		}
		else if (_nextRoundSurfaceFight) {
			_thisRoundSurfaceFight = true;
			_teamDeterminer = 0;
			// Intentionally not setting the nextRound to false here to prevent the same special round happening twice in a row.
			IsSpecialEventHappeningNextRound = false;
		}
	}
}

internal sealed class NextRoundSurfaceFightConfig {
	public bool IsEnabled { get; set; } = true;
	public ushort RarityWeight { get; set; } = 5;
}
