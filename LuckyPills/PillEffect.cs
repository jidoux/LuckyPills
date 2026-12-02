
using LuckyPills.Effects;
using System.Reflection;

namespace LuckyPills;

/// <summary>
/// See use of this interface later on; used to pick what pills are active in debug mode.
/// </summary>
internal interface IDebugPickPills;

/// <summary>
/// The contract of all pill effects. All virtual fields are virtual due to interface segregation.
/// </summary>
internal interface IPillEffect {
	public bool IsEnabled(Player player);
	public virtual string DisplayText => "";
	public virtual Duration PossibleDurationRangeInclusive => new(int.MaxValue, int.MaxValue); // Default to max duration.
	/// <summary>
	/// 100 is the base priority, 10 would be 10 times rarer than base, etc.
	/// </summary>
	public ushort RarityWeight => throw new NotImplementedException();
	public void OnEnabled(Player player, int duration);
	public virtual void OnDisabled(Player player, bool playerDying = false) { }
	public virtual void OnRoundStarting() { /*Fairly rare for effects to have this, but its a generic cleanup thing which is sometimes just defensive.*/ }
	public EffectCapabilities Capabilities { get; }
}

internal static class PillEffectOrchestrator {
	/// <summary>
	/// This is global for performance reasons. A better data type for it would be IReadOnlyCollection, but using an array for perf.
	/// I'm also keeping this here due to static initialization order with _enabledEffects.
	/// </summary>
	public static IPillEffect[] AllPillEffects { get; private set; } = null!;

	/// <summary>
	/// This is populated of all enabled effects everytime a Painkiller is used. i want to initialize its size to the
	/// possible max to avoid overhead later on.
	/// </summary>
	private static IPillEffect[] _enabledEffects = null!;
	public static int EnabledEffectsLength => _enabledEffects.Length;
	public static bool IsSpecialEventHappeningNextRound { get; set; } = false;

	/// <summary>
	/// This gets called right when the config loads. This is how I both cache all pill effects at startup
	/// and have each pill effect instance read the config value.
	/// </summary>
	public static void SetupPillEffects() {
		AllPillEffects = PillEffectPopulator.GetAllPillEffects();
		_enabledEffects = new IPillEffect[AllPillEffects.Length];
	}

	public static void RunRandom(Player player) {
		IPillEffect? selectedEffect = GetRandomPillEffect(player);
		LogCallIfDebug("RunRandom; effect: " + selectedEffect?.GetType()?.Name ?? "ITS NULL IDK");
		if (selectedEffect is null) {
			Logger.Warn("There are no enabled effects to select.");
			return;
		}
		ActivateEffect(player, selectedEffect);
	}

	public static IPillEffect? GetRandomPillEffect(Player player) {
		if (NextRoundDummyPillRound.ShouldSpawnADummy(player)) {
			return new DummyPills(Plugin.Singleton.Config.DummyPills);
		}
		if (GoodEffectsOnly.TryGetGoodEffectIfPlayerIsOnlyReceivingGoodEffects(player, out IPillEffect? goodEffect)) {
			return goodEffect;
		}
		if (DisplayNextPill.WasThisPillPredetermined(player, out IPillEffect? predeterminedEffect)) {
			return predeterminedEffect;
		}
		ushort totalWeight = 0;
		ushort totalEnabledPills = 0;
		for (int i = 0; i < AllPillEffects.Length; i++) {
			if (AllPillEffects[i].IsEnabled(player)) {
				totalWeight += AllPillEffects[i].RarityWeight;
				_enabledEffects[totalEnabledPills] = AllPillEffects[i];
				totalEnabledPills++;
			}
		}
		if (totalEnabledPills == 0) {
			return null; // Signal to the caller that some error occurred - think Result<T>
		}
		int randomRoll = Random.Range(0, totalWeight);
		uint cumulativeWeightSum = 0;
		for (int i = 0; i < totalEnabledPills; i++) {
			cumulativeWeightSum += _enabledEffects[i].RarityWeight;
			if (randomRoll < cumulativeWeightSum) {
				LogCallIfDebug($"GetRandomPillEffect: there are {totalEnabledPills} enabled pills with a total weight of {totalWeight}. The selected pill has a weight of {_enabledEffects[i].RarityWeight}, rolled with a {((float)_enabledEffects[i].RarityWeight / (float)totalWeight * 100f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)}% chance at this moment.");
				return _enabledEffects[i];
			}
		}
		// I figure returning the last enabled element is a reasonable fallback...
		return _enabledEffects[totalEnabledPills - 1];
	}

	public static void ActivateEffect(Player player, IPillEffect selectedEffect, bool showPillMessage = true) {
		int duration = selectedEffect.PossibleDurationRangeInclusive.Random;
		selectedEffect.OnEnabled(player, duration);
		string textToDisplay = AddDurationToHintText(selectedEffect.DisplayText, duration);
		// Some effects have no DisplayText because I needed better control, plus had one where I simply didn't want to send the hint text.
		if (textToDisplay.Length > 0 && showPillMessage) {
			player.SendHint(textToDisplay);
		}
		if (duration != int.MaxValue) { // its default value is MaxValue which effectively means its nothing/I don't care.
			Timing.CallDelayed(duration, () => selectedEffect.OnDisabled(player)); // Can sometimes just do nothing if OnDisabled isn't overriden.
		}
	}

	/// <summary>
	/// Generally this is used for certain effects to be involved with other effects.
	/// </summary>
	[Flags]
	public enum EffectCapabilities {
		None = 0,
		/// <summary>
		/// Used because there is 1 rare effect which gives you all vomit effects.
		/// </summary>
		VomitEffect = 1 << 0,
		/// <summary>
		/// Used because there is 1 rare effect which gives you "all effects".
		/// </summary>
		CandidateForGiveAll = 1 << 1,
		EveryGoodEffect = 1 << 2,
		/// <summary>
		/// Used for a pill effect which permanently changes the player in certain ways.
		/// </summary>
		GoodAsPermanent = 1 << 3,
		/// <summary>
		/// Used for the special "next round" where every pill is good. Intentionally separate from the EveryGoodEffect
		/// since that one gives you all the effects at once so can't give as many for it to be fun.
		/// </summary>
		GoodEffectPool = 1 << 4,
	}

	internal readonly struct Duration(int minimum, int maximum) {
		public int Random => UnityEngine.Random.Range(minimum, maximum);
	}
}

/// <summary>
/// This got kinda ugly so made a separate class for it. Its SOLE purpose is to populate a global static field
/// which contains all the pill effects.
/// </summary>
internal static class PillEffectPopulator {
	public static IPillEffect[] GetAllPillEffects() {
#if DEBUG
		return typeof(IPillEffect).Assembly.GetTypes()
			.Where(x => typeof(IDebugPickPills).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
			.Select(InitializeEffectRespectingConfigValues)
			.ToArray();
#else
		return typeof(IPillEffect).Assembly.GetTypes()
			.Where(x => typeof(IPillEffect).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
			.Select(InitializeEffectRespectingConfigValues)
			.ToArray();
#endif
	}

	private static IPillEffect InitializeEffectRespectingConfigValues(Type effectType) {
		PropertyInfo? configProperty = typeof(Config).GetProperty(effectType.Name, BindingFlags.Instance | BindingFlags.Public);

		object? matchingConfig = configProperty?.GetValue(Plugin.Singleton.Config);
		if (matchingConfig is not null) {
			ConstructorInfo? configCtor = effectType.GetConstructor([matchingConfig.GetType()]);
			if (configCtor is not null) {
				return (IPillEffect)configCtor.Invoke([matchingConfig]);
			}
		}
		throw new InvalidOperationException($"{effectType.Name} has incorrect/nonexistent config setup... this is a bug which needs to be fixed.");
	}
}
