using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Player.Teleport
{
    public sealed class TeleportFeature : Feature
    {
        private Vector3 _waypointPosition;
        private float _waypointYaw;
        private bool _hasWaypoint;

        public TeleportFeature()
            : base(true)
        {
            BlinkDistance = Register(new FloatOption("blinkDistance", 8f, 1f, 50f));
            BlinkDistance.Suffix = "m";

            BlinkForward = Register(new CommandOption("blinkForward", Blink));
            BlinkForward.EnabledWhen = () => IsActive;

            SaveWaypoint = Register(new CommandOption("saveWaypoint", StoreWaypoint));
            SaveWaypoint.EnabledWhen = () => IsActive;

            RecallWaypoint = Register(new CommandOption("recallWaypoint", RecallToWaypoint));
            RecallWaypoint.EnabledWhen = () => IsActive;
        }

        public FloatOption BlinkDistance { get; }

        public CommandOption BlinkForward { get; }

        public CommandOption SaveWaypoint { get; }

        public CommandOption RecallWaypoint { get; }

        public override string Id => "teleport";

        public override FeatureCategory Category => FeatureCategory.Player;

        public override bool IsToggleable => false;

        private static bool TryResolvePlayer(out global::Player player)
        {
            player = GameState.LocalPlayer;
            if ((bool)player && (bool)player.Transform && (bool)player.CamObject)
            {
                return true;
            }

            player = null;
            Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
            return false;
        }

        private void Blink()
        {
            if (!TryResolvePlayer(out var player))
            {
                return;
            }

            var eye = player.CamObject;
            var destination = player.Transform.position + eye.forward * BlinkDistance.Value;

            player.LocalTeleport(destination, eye.eulerAngles.y, true);
            Notifier.Push(Strings.Get("notify.teleported"), NotificationKind.Success);
        }

        private void StoreWaypoint()
        {
            if (!TryResolvePlayer(out var player))
            {
                return;
            }

            _waypointPosition = player.Transform.position;
            _waypointYaw = player.CamObject.eulerAngles.y;
            _hasWaypoint = true;

            Notifier.Push(Strings.Get("notify.waypointSaved"), NotificationKind.Success);
        }

        private void RecallToWaypoint()
        {
            if (!TryResolvePlayer(out var player))
            {
                return;
            }

            if (!_hasWaypoint)
            {
                Notifier.Push(Strings.Get("notify.waypointMissing"), NotificationKind.Warning);
                return;
            }

            player.LocalTeleport(_waypointPosition, _waypointYaw, true);
            Notifier.Push(Strings.Get("notify.teleported"), NotificationKind.Success);
        }
    }
}
