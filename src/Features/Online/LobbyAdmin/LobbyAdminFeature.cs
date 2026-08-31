using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using Steamworks;

namespace FishyClient.Features.Online.LobbyAdmin
{
    public sealed class LobbyAdminFeature : Feature
    {
        private readonly List<global::Player> _targets = new List<global::Player>();

        public LobbyAdminFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            HealAmount = Register(new IntOption("healAmount", 100, 1, 100));
            HealTarget = Register(new CommandOption("healTarget", ExecuteHeal));
            KickTarget = Register(new CommandOption("kickTarget", ExecuteKick));

            HealTarget.EnabledWhen = () => IsActive;
            KickTarget.EnabledWhen = () => IsActive && Target.Index != PlayerTargets.EveryoneIndex;
        }

        public override string Id => "lobbyAdmin";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public IntOption HealAmount { get; }

        public CommandOption HealTarget { get; }

        public CommandOption KickTarget { get; }

        private void ExecuteHeal()
        {
            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: true, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            var healed = 0;
            for (var index = 0; index < _targets.Count; index++)
            {
                var vitals = _targets[index].Vitals;
                if (!(bool)vitals)
                {
                    continue;
                }

                vitals.Heal(HealAmount.Value);
                healed++;
            }

            Notifier.Push(Strings.Format("notify.playersHealed", healed), NotificationKind.Success);
        }

        private void ExecuteKick()
        {
            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return;
            }

            var connections = (bool)ConnectionManager.Instance ? ConnectionManager.Instance : null;
            if (connections == null || !ConnectionManager.IsUsingSteam)
            {
                Notifier.Push(Strings.Get("notify.kickUnavailable"), NotificationKind.Warning);
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: false, _targets);
            if (_targets.Count == 0)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            var target = _targets[0];
            var name = PlayerTargets.DisplayName(target);
            connections.KickSteamUserIfConnected(new CSteamID(target.SteamID));
            Notifier.Push(Strings.Format("notify.playerKicked", name), NotificationKind.Success);
        }
    }
}
