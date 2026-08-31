using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;

namespace FishyClient.Features.Fun.SeagullRide
{
    public sealed class SeagullRideFeature : Feature
    {
        private static readonly AccessTools.FieldRef<BirdManager, List<Bird>> Flock =
            AccessTools.FieldRefAccess<BirdManager, List<Bird>>("_flyingBirds");

        private Bird _mount;

        public SeagullRideFeature()
        {
            HeightOffset = Register(new FloatOption("heightOffset", 1.5f, 0f, 6f));
            HeightOffset.Suffix = "m";
        }

        public override string Id => "seagullRide";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public FloatOption HeightOffset { get; }

        public Bird Mount => (bool)_mount && !_mount.IsDead ? _mount : null;

        public override void Tick()
        {
            if (!IsActive || (bool)Mount)
            {
                return;
            }

            Notifier.Push(Strings.Get("notify.noSeagull"), NotificationKind.Warning);
            Enabled.Value = false;
        }

        protected override void OnActivated()
        {
            _mount = FindNearestSeagull();
        }

        protected override void OnDeactivated()
        {
            _mount = null;
        }

        private static Bird FindNearestSeagull()
        {
            var local = GameState.LocalPlayer;
            if (!(bool)BirdManager.Instance || !(bool)local || !(bool)local.Transform)
            {
                return null;
            }

            var origin = local.Transform.position;
            var flock = Flock(BirdManager.Instance);
            Bird nearest = null;
            var nearestDistance = float.MaxValue;

            for (var index = 0; index < flock.Count; index++)
            {
                var bird = flock[index];
                if (!(bool)bird || bird.IsDead)
                {
                    continue;
                }

                var distance = (bird.transform.position - origin).sqrMagnitude;
                if (distance >= nearestDistance)
                {
                    continue;
                }

                nearest = bird;
                nearestDistance = distance;
            }

            return nearest;
        }
    }
}
