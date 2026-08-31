using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Fun.PhysicsPlayground
{
    public sealed class PhysicsPlaygroundFeature : Feature
    {
        private Vector3 _originalGravity;
        private bool _hasOriginalGravity;

        public PhysicsPlaygroundFeature()
        {
            GravityScale = Register(new FloatOption("gravityScale", 1f, -2f, 3f));
            GravityScale.Suffix = "x";
            LaunchForce = Register(new FloatOption("launchForce", 25f, 5f, 100f));
            LaunchHeldItem = Register(new CommandOption("launchHeldItem", Launch));
            LaunchHeldItem.EnabledWhen = () => GameState.IsInGame;
        }

        public override string Id => "physicsPlayground";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public FloatOption GravityScale { get; }

        public FloatOption LaunchForce { get; }

        public CommandOption LaunchHeldItem { get; }

        public override void OnInitialized()
        {
            GravityScale.Changed += HandleGravityScaleChanged;
        }

        protected override void OnActivated()
        {
            if (!_hasOriginalGravity)
            {
                _originalGravity = Physics.gravity;
                _hasOriginalGravity = true;
            }

            ApplyGravity();
        }

        protected override void OnDeactivated()
        {
            if (_hasOriginalGravity)
            {
                Physics.gravity = _originalGravity;
            }
        }

        private void HandleGravityScaleChanged()
        {
            if (IsActive)
            {
                ApplyGravity();
            }
        }

        private void ApplyGravity()
        {
            Physics.gravity = _originalGravity * GravityScale.Value;
        }

        private void Launch()
        {
            var camera = GameState.ActiveCamera;
            var item = FindHeldItem();
            if (!(bool)camera || !(bool)item)
            {
                Notifier.Push(Strings.Get("notify.noHeldItem"), NotificationKind.Warning);
                return;
            }

            item.Drop(calledFromLocal: true, dropForce: camera.transform.forward * LaunchForce.Value);
            Notifier.Push(Strings.Get("notify.itemLaunched"), NotificationKind.Success);
        }

        private static Item FindHeldItem()
        {
            if (!GameState.TryGetLocalPlayer(out var player) || !(bool)player.Holding)
            {
                return null;
            }

            var held = player.Holding.HeldItem;
            return (bool)held && !held.IsInInventory ? held : null;
        }
    }
}
