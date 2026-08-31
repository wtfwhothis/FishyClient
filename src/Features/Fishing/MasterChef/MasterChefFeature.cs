using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Features.Online;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Fishing.MasterChef
{
    public sealed class MasterChefFeature : Feature
    {
        private const float PerfectCookness = 1f;
        private const float UnstampedMultiplier = 1f;

        private readonly List<Item> _nearby = new List<Item>();

        public MasterChefFeature()
            : base(true)
        {
            Radius = Register(new FloatOption("radius", 25f, 5f, 100f));
            Radius.Suffix = "m";

            WorthMultiplier = Register(new FloatOption("worthMultiplier", 5f, 2f, 25f));
            WorthMultiplier.Suffix = "x";

            GrillNearby = Register(new CommandOption("grillNearby", ExecuteGrillNearby));
            StampNearby = Register(new CommandOption("stampNearby", ExecuteStampNearby));

            GrillNearby.EnabledWhen = () => IsActive;
            StampNearby.EnabledWhen = () => IsActive;
        }

        public override string Id => "masterChef";

        public override FeatureCategory Category => FeatureCategory.Fishing;

        public override bool IsToggleable => false;

        public FloatOption Radius { get; }

        public FloatOption WorthMultiplier { get; }

        public CommandOption GrillNearby { get; }

        public CommandOption StampNearby { get; }

        private void ExecuteGrillNearby()
        {
            if (!PlayerTargets.TryPrepare(out var server, out var local))
            {
                return;
            }

            CollectNearby(local);

            var grilled = 0;
            for (var index = 0; index < _nearby.Count; index++)
            {
                var item = _nearby[index];
                if (item.Cookness >= PerfectCookness)
                {
                    continue;
                }

                server.GrillItemInLava(item);
                grilled++;
            }

            if (grilled == 0)
            {
                Notifier.Push(Strings.Get("notify.noItemsNearby"), NotificationKind.Warning);
                return;
            }

            Notifier.Push(Strings.Format("notify.itemsGrilled", grilled), NotificationKind.Success);
        }

        private void ExecuteStampNearby()
        {
            if (!PlayerTargets.TryPrepare(out var server, out var local))
            {
                return;
            }

            CollectNearby(local);

            var multiplier = WorthMultiplier.Value;
            var stamped = 0;
            for (var index = 0; index < _nearby.Count; index++)
            {
                var item = _nearby[index];
                if (item.KillScoreMultiplier != UnstampedMultiplier)
                {
                    continue;
                }

                server.SetItemMultiplier(item, multiplier);
                stamped++;
            }

            if (stamped == 0)
            {
                Notifier.Push(Strings.Get("notify.noItemsNearby"), NotificationKind.Warning);
                return;
            }

            Notifier.Push(Strings.Format("notify.itemsStamped", stamped), NotificationKind.Success);
        }

        private void CollectNearby(global::Player local)
        {
            _nearby.Clear();

            var origin = local.Transform.position;
            var reachSquared = Radius.Value * Radius.Value;

            foreach (var item in ItemManager.Items.Values)
            {
                if (!(bool)item || item.IsDeinitializing || item.IsInInventory)
                {
                    continue;
                }

                if ((item.transform.position - origin).sqrMagnitude > reachSquared)
                {
                    continue;
                }

                _nearby.Add(item);
            }
        }
    }
}
