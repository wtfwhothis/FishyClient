using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.World.SpawnEditor
{
    public sealed class SpawnEditorFeature : Feature
    {
        private Vector3 _originalPosition;
        private float _originalYaw;
        private Vector3 _appliedPosition;
        private bool _hasOverride;

        public SpawnEditorFeature()
            : base(true)
        {
            SetSpawnHere = Register(new CommandOption("setSpawnHere", ExecuteSetSpawnHere));
            ResetSpawn = Register(new CommandOption("resetSpawn", ExecuteResetSpawn));
            RecallBoat = Register(new CommandOption("recallBoat", ExecuteRecallBoat));
        }

        public override string Id => "spawnEditor";

        public override FeatureCategory Category => FeatureCategory.World;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public CommandOption SetSpawnHere { get; }

        public CommandOption ResetSpawn { get; }

        public CommandOption RecallBoat { get; }

        private static bool RequireHost()
        {
            if (GameState.IsHost)
            {
                return true;
            }

            Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
            return false;
        }

        private static bool TryGetLocalTransform(out Transform transform)
        {
            transform = null;

            if (!GameState.TryGetLocalPlayer(out var local) || !(bool)local.Transform)
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return false;
            }

            transform = local.Transform;
            return true;
        }

        private void ExecuteSetSpawnHere()
        {
            if (!RequireHost() || !TryGetLocalTransform(out var transform))
            {
                return;
            }

            if (!_hasOverride || SpawnManager.PlayerSpawnPos != _appliedPosition)
            {
                _originalPosition = SpawnManager.PlayerSpawnPos;
                _originalYaw = SpawnManager.PlayerSpawnRot;
            }

            _appliedPosition = transform.position;
            _hasOverride = true;

            SpawnManager.PlayerSpawnPos = _appliedPosition;
            SpawnManager.PlayerSpawnRot = transform.eulerAngles.y;

            Notifier.Push(Strings.Get("notify.spawnPointSet"), NotificationKind.Success);
        }

        private void ExecuteResetSpawn()
        {
            if (!RequireHost())
            {
                return;
            }

            if (!_hasOverride)
            {
                Notifier.Push(Strings.Get("notify.spawnPointUnchanged"), NotificationKind.Warning);
                return;
            }

            SpawnManager.PlayerSpawnPos = _originalPosition;
            SpawnManager.PlayerSpawnRot = _originalYaw;
            _hasOverride = false;

            Notifier.Push(Strings.Get("notify.spawnPointReset"), NotificationKind.Success);
        }

        private void ExecuteRecallBoat()
        {
            if (!RequireHost() || !TryGetLocalTransform(out var transform))
            {
                return;
            }

            if (!(bool)BoatManager.Instance || !(bool)BoatManager.Boat || !(bool)BoatManager.Boat.HiddenPhysicsRig)
            {
                Notifier.Push(Strings.Get("notify.noBoat"), NotificationKind.Warning);
                return;
            }

            BoatManager.Instance.TryMoveBoat(
                transform.position,
                Quaternion.Euler(0f, transform.eulerAngles.y, 0f));

            Notifier.Push(Strings.Get("notify.boatRecalled"), NotificationKind.Success);
        }
    }
}
