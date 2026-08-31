using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Online.PlayerTeleport
{
    public sealed class PlayerTeleportFeature : Feature
    {
        private readonly List<global::Player> _targets = new List<global::Player>();

        public PlayerTeleportFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            LaunchHeight = Register(new FloatOption("launchHeight", 30f, 5f, 200f));
            LaunchHeight.Suffix = "m";

            BringToMe = Register(new CommandOption("bringToMe", ExecuteBringToMe));
            GoToPlayer = Register(new CommandOption("goToPlayer", ExecuteGoToPlayer));
            LaunchUp = Register(new CommandOption("launchUp", ExecuteLaunchUp));

            BringToMe.EnabledWhen = () => IsActive;
            LaunchUp.EnabledWhen = () => IsActive;
            GoToPlayer.EnabledWhen = () => IsActive && Target.Index != PlayerTargets.EveryoneIndex;
        }

        public override string Id => "playerTeleport";

        public override FeatureCategory Category => FeatureCategory.Online;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public FloatOption LaunchHeight { get; }

        public CommandOption BringToMe { get; }

        public CommandOption GoToPlayer { get; }

        public CommandOption LaunchUp { get; }

        private void ExecuteBringToMe()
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

            var destination = local.Transform.position;
            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets[index];
                server.TeleportPlayer(target, destination, PlayerTargets.YawOf(target));
            }

            Notifier.Push(Strings.Format("notify.playersTeleported", _targets.Count), NotificationKind.Success);
        }

        private void ExecuteGoToPlayer()
        {
            if (!PlayerTargets.TryPrepare(out var server, out var local))
            {
                return;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: true, _targets);
            if (_targets.Count == 0 || !(bool)_targets[0].Transform)
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return;
            }

            var target = _targets[0];
            server.TeleportPlayer(local, target.Transform.position, PlayerTargets.YawOf(local));
            Notifier.Push(
                Strings.Format("notify.movedToPlayer", PlayerTargets.DisplayName(target)),
                NotificationKind.Success);
        }

        private void ExecuteLaunchUp()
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

            var lift = Vector3.up * LaunchHeight.Value;
            for (var index = 0; index < _targets.Count; index++)
            {
                var target = _targets[index];
                if (!(bool)target.Transform)
                {
                    continue;
                }

                server.TeleportPlayer(target, target.Transform.position + lift, PlayerTargets.YawOf(target));
            }

            Notifier.Push(Strings.Format("notify.playersLaunched", _targets.Count), NotificationKind.Success);
        }
    }
}
