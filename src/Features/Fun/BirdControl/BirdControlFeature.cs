using System.Collections.Generic;
using System.Reflection;
using FishyClient.Core;
using FishyClient.Features.Online;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.BirdControl
{
    public sealed class BirdControlFeature : Feature
    {
        private static readonly FieldInfo SpawnableCatalogue = AccessTools.Field(typeof(GameInfo), "_nameToSpawnable");

        private static readonly AccessTools.FieldRef<AlbatrossSpawner, Albatross> SpawnerPrefab =
            AccessTools.FieldRefAccess<AlbatrossSpawner, Albatross>("_albatrossPrefab");

        private static readonly AccessTools.FieldRef<AlbatrossSpawner, Transform> SpawnerPoint =
            AccessTools.FieldRefAccess<AlbatrossSpawner, Transform>("_spawnPoint");

        private static readonly AccessTools.FieldRef<Albatross, global::Player> AlbatrossTarget =
            AccessTools.FieldRefAccess<Albatross, global::Player>("_targetPlayer");

        private readonly List<global::Player> _targets = new List<global::Player>();

        private global::Player _flockAnchor;

        public BirdControlFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            SummonAlbatross = Register(new CommandOption("summonAlbatross", ExecuteSummonAlbatross));
            HuntTarget = Register(new CommandOption("huntTarget", ExecuteHuntTarget));
            CallFlock = Register(new CommandOption("callFlock", ExecuteCallFlock));

            HuntTarget.EnabledWhen = () => Target.Index != PlayerTargets.EveryoneIndex;
            CallFlock.EnabledWhen = () => Target.Index != PlayerTargets.EveryoneIndex;
        }

        public override string Id => "birdControl";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public CommandOption SummonAlbatross { get; }

        public CommandOption HuntTarget { get; }

        public CommandOption CallFlock { get; }

        public global::Player FlockAnchor => (bool)_flockAnchor ? _flockAnchor : null;

        private void ExecuteSummonAlbatross()
        {
            if (!TryPrepare(out var local))
            {
                return;
            }

            if ((bool)BossManager.Boss)
            {
                Notifier.Push(Strings.Get("notify.bossAlreadyActive"), NotificationKind.Warning);
                return;
            }

            var spawner = FindSpawner();
            var prefab = ResolvePrefab(spawner);
            if (!(bool)prefab)
            {
                Notifier.Push(Strings.Get("notify.albatrossUnavailable"), NotificationKind.Warning);
                return;
            }

            var point = (bool)spawner ? SpawnerPoint(spawner) : null;
            var ground = local.Transform.position;
            var position = (bool)point ? point.position : new Vector3(ground.x, prefab.FlyHeight, ground.z);
            var rotation = (bool)point ? point.rotation : Quaternion.identity;

            var albatross = Object.Instantiate(prefab, position, rotation);
            Server.Instance.Spawn(albatross.gameObject);

            Notifier.Push(Strings.Format("notify.spawned", prefab.GetName()), NotificationKind.Success);
        }

        private void ExecuteHuntTarget()
        {
            if (!TryPrepare(out _) || !TryResolveTarget(out var target))
            {
                return;
            }

            if ((bool)target.Dying && target.Dying.IsDead)
            {
                Notifier.Push(Strings.Get("notify.targetIsDead"), NotificationKind.Warning);
                return;
            }

            var albatross = FindAlbatross();
            if (!(bool)albatross)
            {
                Notifier.Push(Strings.Get("notify.noAlbatross"), NotificationKind.Warning);
                return;
            }

            albatross.ResetTarget();
            AlbatrossTarget(albatross) = target;

            Notifier.Push(
                Strings.Format("notify.albatrossHunting", PlayerTargets.DisplayName(target)),
                NotificationKind.Success);
        }

        private void ExecuteCallFlock()
        {
            if (!TryPrepare(out _) || !TryResolveTarget(out var target))
            {
                return;
            }

            if (_flockAnchor == target)
            {
                _flockAnchor = null;
                Notifier.Push(Strings.Get("notify.flockReleased"), NotificationKind.Info);
                return;
            }

            _flockAnchor = target;
            Notifier.Push(
                Strings.Format("notify.flockCalled", PlayerTargets.DisplayName(target)),
                NotificationKind.Success);
        }

        private static bool TryPrepare(out global::Player local)
        {
            local = null;

            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return false;
            }

            if (!GameState.TryGetLocalPlayer(out local) || !(bool)local.Transform)
            {
                local = null;
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            return true;
        }

        private bool TryResolveTarget(out global::Player target)
        {
            target = null;

            PlayerTargets.Resolve(Target.Index, includeSelf: true, _targets);
            if (_targets.Count == 0 || !(bool)_targets[0] || !(bool)_targets[0].Transform)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return false;
            }

            target = _targets[0];
            return true;
        }

        private static AlbatrossSpawner FindSpawner()
        {
            var found = Object.FindObjectsByType<AlbatrossSpawner>(FindObjectsInactive.Exclude);
            for (var index = 0; index < found.Length; index++)
            {
                if ((bool)found[index])
                {
                    return found[index];
                }
            }

            return null;
        }

        private static Albatross FindAlbatross()
        {
            var boss = BossManager.Boss as Albatross;
            if ((bool)boss && !boss.IsDead)
            {
                return boss;
            }

            var found = Object.FindObjectsByType<Albatross>(FindObjectsInactive.Exclude);
            for (var index = 0; index < found.Length; index++)
            {
                var albatross = found[index];
                if ((bool)albatross && !albatross.IsDead)
                {
                    return albatross;
                }
            }

            return null;
        }

        private static Albatross ResolvePrefab(AlbatrossSpawner spawner)
        {
            if ((bool)spawner)
            {
                var referenced = SpawnerPrefab(spawner);
                if ((bool)referenced)
                {
                    return referenced;
                }
            }

            var catalogue = SpawnableCatalogue == null
                ? null
                : SpawnableCatalogue.GetValue(null) as Dictionary<string, Item>;

            if (catalogue == null)
            {
                return null;
            }

            foreach (var spawnable in catalogue.Values)
            {
                if (!(bool)spawnable)
                {
                    continue;
                }

                var albatross = spawnable.GetComponent<Albatross>();
                if ((bool)albatross)
                {
                    return albatross;
                }
            }

            return null;
        }
    }
}
