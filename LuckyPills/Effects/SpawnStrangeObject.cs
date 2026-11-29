namespace LuckyPills.Effects;

internal sealed class SpawnStrangeObject(SpawnStrangeObjectConfig config) : IPillEffect {
	public bool IsEnabled(Player player) => config.IsEnabled;
	public string DisplayText { get; } = "You've spawned a strange object for {duration} seconds";
	public Duration PossibleDurationRangeInclusive => new(config.MinDuration, config.MaxDuration);
	public ushort RarityWeight => config.RarityWeight;
	// Initially it was permanent but I wanted it to have collision so I was concerned about people being stuck.
	public EffectCapabilities Capabilities { get; } = EffectCapabilities.GoodAsPermanent;

	public void OnEnabled(Player player, int duration) {
		float scale = Random.Range(0.7f, 1.7f);

		// Finding where the player is looking if possible
		Vector3 spawnPosition = player.Position + player.Rotation * Vector3.forward * (1.5f + scale);
		if (player.Camera is not null) {
			Vector3 origin = player.Camera.position + player.Camera.forward * 0.5f;
			if (Physics.Raycast(origin, player.Camera.forward, out RaycastHit hit, maxDistance: 100f, layerMask: ~0, queryTriggerInteraction: QueryTriggerInteraction.Ignore)) {
				// +1 up because the drop logic below assumes spawnPosition is 1 unit above the floor
				spawnPosition = hit.point + Vector3.up;
			}
		}

		PrimitiveObjectToy toy = PrimitiveObjectToy.Create(spawnPosition, player.Rotation, Vector3.one * scale, null, false);
		toy.Type = (PrimitiveType)Random.Range(0, 4); // I only want to use a sphere, capsule, cylinder, or cube
		toy.Color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.7f, 1f);

		// Before scaling the cube and sphere = 1 unit tall, capsule and cylinder = 2 units.
		float topOffset = toy.Type is PrimitiveType.Capsule or PrimitiveType.Cylinder ? scale : scale * 0.5f;

		// Dropping the toy so it spawns on the floor
		toy.Position += Vector3.down * (1f - topOffset);
		toy.Spawn();
		Timing.CallDelayed(duration, () => {
			// Using my own OnDisabled logic because its just simpler for this situation.
			if (toy.Base is not null) {
				toy.Destroy();
			}
		});
	}
}

internal sealed class SpawnStrangeObjectConfig {
	public bool IsEnabled { get; set; } = true;
	public int MinDuration { get; set; } = 60;
	public int MaxDuration { get; set; } = 300;
	public ushort RarityWeight { get; set; } = 85;
}
