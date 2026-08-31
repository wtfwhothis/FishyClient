using System.Collections.Generic;
using FishNet;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Fun.RemoteDetonator
{
    public sealed class RemoteDetonatorFeature : Feature
    {
        private readonly List<Explosive> _inRange = new List<Explosive>();

        public RemoteDetonatorFeature()
            : base(true)
        {
            Radius = Register(new FloatOption("radius", 40f, 5f, 150f));
            Radius.Suffix = "m";

            Instant = Register(new BoolOption("instant", true));

            DetonateNearest = Register(new CommandOption("detonateNearest", ExecuteDetonateNearest));
            DetonateAll = Register(new CommandOption("detonateAll", ExecuteDetonateAll));

            DetonateNearest.EnabledWhen = () => GameState.IsInGame;
            DetonateAll.EnabledWhen = () => GameState.IsInGame;
        }

        public override string Id => "remoteDetonator";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public FloatOption Radius { get; }

        public BoolOption Instant { get; }

        public CommandOption DetonateNearest { get; }

        public CommandOption DetonateAll { get; }

        private void ExecuteDetonateNearest()
        {
            if (!TryPrepare(out var server, out var local, out var tick))
            {
                return;
            }

            var origin = local.Transform.position;
            if (!Collect(origin))
            {
                return;
            }

            var nearest = _inRange[0];
            var bestDistance = (nearest.transform.position - origin).sqrMagnitude;

            for (var index = 1; index < _inRange.Count; index++)
            {
                var candidate = _inRange[index];
                var distance = (candidate.transform.position - origin).sqrMagnitude;
                if (distance >= bestDistance)
                {
                    continue;
                }

                bestDistance = distance;
                nearest = candidate;
            }

            server.ActivateExplosive(nearest, tick, forced: true, instant: Instant.Value, playerWhoForced: local);
            Notifier.Push(Strings.Format("notify.explosivesDetonated", 1), NotificationKind.Success);
        }

        private void ExecuteDetonateAll()
        {
            if (!TryPrepare(out var server, out var local, out var tick))
            {
                return;
            }

            if (!Collect(local.Transform.position))
            {
                return;
            }

            for (var index = 0; index < _inRange.Count; index++)
            {
                server.ActivateExplosive(
                    _inRange[index],
                    tick,
                    forced: true,
                    instant: Instant.Value,
                    playerWhoForced: local);
            }

            Notifier.Push(
                Strings.Format("notify.explosivesDetonated", _inRange.Count),
                NotificationKind.Success);
        }

        private bool TryPrepare(out Server server, out global::Player local, out uint tick)
        {
            server = (bool)Server.Instance ? Server.Instance : null;
            local = GameState.LocalPlayer;

            var timeManager = InstanceFinder.TimeManager;
            tick = (bool)timeManager ? timeManager.Tick : 0u;

            if (server == null || local == null || !(bool)local.Transform || !(bool)timeManager)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            return true;
        }

        private bool Collect(Vector3 origin)
        {
            _inRange.Clear();

            var limit = Radius.Value * Radius.Value;
            foreach (var entry in ItemManager.Items)
            {
                var item = entry.Value;
                if (!(bool)item)
                {
                    continue;
                }

                var explosive = item.Explosive;
                if (!(bool)explosive || explosive.IsDeinitializing)
                {
                    continue;
                }

                if ((explosive.transform.position - origin).sqrMagnitude > limit)
                {
                    continue;
                }

                _inRange.Add(explosive);
            }

            if (_inRange.Count != 0)
            {
                return true;
            }

            Notifier.Push(Strings.Get("notify.noExplosives"), NotificationKind.Warning);
            return false;
        }
    }
}
