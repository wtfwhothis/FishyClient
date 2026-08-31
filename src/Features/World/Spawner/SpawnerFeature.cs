using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.World.Spawner
{
    public sealed class SpawnerFeature : Feature
    {
        private const float SpawnDistance = 2f;
        private const float SpawnSpacing = 0.6f;

        public SpawnerFeature()
            : base(true)
        {
            SpawnIndex = Register(new IntOption("spawnIndex", 0, 0, 40));
            SpawnCount = Register(new IntOption("spawnCount", 1, 1, 20));
            SpawnSelected = Register(new CommandOption("spawnSelected", SpawnSelectedCreature));
        }

        public override string Id => "spawner";

        public override FeatureCategory Category => FeatureCategory.World;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public IntOption SpawnIndex { get; }

        public IntOption SpawnCount { get; }

        public CommandOption SpawnSelected { get; }

        private void SpawnSelectedCreature()
        {
            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return;
            }

            var available = GameInfo.AllCreatureCount;
            if (available <= 0 || !TryGetSpawnOrigin(out var origin))
            {
                return;
            }

            var prefab = GameInfo.GetCreature(Mathf.Clamp(SpawnIndex.Value, 0, available - 1));
            if (!(bool)prefab)
            {
                return;
            }

            for (var index = 0; index < SpawnCount.Value; index++)
            {
                var position = origin + Vector3.up * (index * SpawnSpacing);
                var spawned = Object.Instantiate(prefab, position, Quaternion.identity);
                Server.Instance.Spawn(spawned.gameObject);
            }

            Notifier.Push(Strings.Format("notify.spawned", prefab.GetName()), NotificationKind.Success);
        }

        private static bool TryGetSpawnOrigin(out Vector3 origin)
        {
            var camera = GameState.ActiveCamera;
            if ((bool)camera)
            {
                var view = camera.transform;
                origin = view.position + view.forward * SpawnDistance;
                return true;
            }

            if (GameState.TryGetLocalPlayer(out var player))
            {
                var body = player.transform;
                origin = body.position + body.forward * SpawnDistance;
                return true;
            }

            origin = Vector3.zero;
            return false;
        }
    }
}
