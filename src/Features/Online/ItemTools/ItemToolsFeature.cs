using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Online.ItemTools
{
    public sealed class ItemToolsFeature : Feature
    {
        private const int HolsteredSlot = -1;

        private readonly List<global::Player> _targets = new List<global::Player>();

        public ItemToolsFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            StealHeldItem = Register(new CommandOption("stealHeldItem", ExecuteStealHeldItem));
            ForceHolster = Register(new CommandOption("forceHolster", ExecuteForceHolster));

            StealHeldItem.EnabledWhen = () => IsActive && Target.Index != PlayerTargets.EveryoneIndex;
            ForceHolster.EnabledWhen = () => IsActive;
        }

        public override string Id => "itemTools";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public CommandOption StealHeldItem { get; }

        public CommandOption ForceHolster { get; }

        private static Item HeldItemOf(global::Player player)
        {
            if (!(bool)player || !(bool)player.Holding)
            {
                return null;
            }

            var held = player.Holding.HeldItem;
            return (bool)held ? held : null;
        }

        private void ExecuteStealHeldItem()
        {
            if (!PlayerTargets.TryPrepare(out var server, out var local))
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: false, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            var victim = _targets[0];
            var stolen = HeldItemOf(victim);
            if (!(bool)stolen)
            {
                Notifier.Push(Strings.Get("notify.noHeldItem"), NotificationKind.Warning);
                return;
            }

            server.RemoveItemFromInventory(victim, stolen);
            server.SetItemHolder(stolen, local, HeldItemOf(local));

            Notifier.Push(
                Strings.Format("notify.itemStolen", PlayerTargets.DisplayName(victim)),
                NotificationKind.Success);
        }

        private void ExecuteForceHolster()
        {
            if (!PlayerTargets.TryPrepare(out var server, out _))
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: false, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            for (var index = 0; index < _targets.Count; index++)
            {
                server.SelectInvSlot(_targets[index], HolsteredSlot);
            }

            Notifier.Push(Strings.Format("notify.playersHolstered", _targets.Count), NotificationKind.Success);
        }
    }
}
