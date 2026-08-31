using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;

namespace FishyClient.Features.Online.Medic
{
    public sealed class MedicFeature : Feature
    {
        private readonly List<global::Player> _targets = new List<global::Player>();

        public MedicFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            Revive = Register(new CommandOption("revive", ExecuteRevive));
            ReviveEveryone = Register(new CommandOption("reviveEveryone", ExecuteReviveEveryone));

            Revive.EnabledWhen = () => IsActive && Target.Index != PlayerTargets.EveryoneIndex;
            ReviveEveryone.EnabledWhen = () => IsActive;
        }

        public override string Id => "medic";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public CommandOption Revive { get; }

        public CommandOption ReviveEveryone { get; }

        private static bool IsDown(global::Player player)
        {
            return (bool)player
                && (bool)player.Vitals
                && player.Vitals.Health <= 0
                && (bool)player.Dying
                && (bool)player.Dying.DeadPlayer;
        }

        private void ExecuteRevive()
        {
            if (!PlayerTargets.TryPrepare(out var server, out _))
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: true, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            var target = _targets[0];
            if (!IsDown(target))
            {
                Notifier.Push(Strings.Get("notify.targetNotDown"), NotificationKind.Warning);
                return;
            }

            server.ResurrectPlayer(target, target.Dying.DeadPlayer);
            Notifier.Push(
                Strings.Format("notify.playerRevived", PlayerTargets.DisplayName(target)),
                NotificationKind.Success);
        }

        private void ExecuteReviveEveryone()
        {
            if (!PlayerTargets.TryPrepare(out var server, out _))
            {
                return;
            }

            PlayerTargets.Resolve(PlayerTargets.EveryoneIndex, includeSelf: true, _targets);

            var revived = 0;
            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets[index];
                if (!IsDown(target))
                {
                    continue;
                }

                server.ResurrectPlayer(target, target.Dying.DeadPlayer);
                revived++;
            }

            if (revived == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            Notifier.Push(Strings.Format("notify.playersRevived", revived), NotificationKind.Success);
        }
    }
}
