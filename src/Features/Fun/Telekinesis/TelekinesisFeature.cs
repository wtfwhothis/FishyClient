using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;

namespace FishyClient.Features.Fun.Telekinesis
{
    public sealed class TelekinesisFeature : Feature
    {
        private const float AimRadius = 0.6f;
        private const float SteerGain = 6f;
        private const int MaxAimHits = 16;

        private static readonly RaycastHit[] AimHits = new RaycastHit[MaxAimHits];

        private Item _grabbed;
        private bool _grabbedUsedGravity;

        public TelekinesisFeature()
        {
            Range = Register(new FloatOption("range", 30f, 5f, 120f));
            Range.Suffix = "m";

            HoldDistance = Register(new FloatOption("holdDistance", 4f, 1f, 15f));
            HoldDistance.Suffix = "m";

            PullSpeed = Register(new FloatOption("pullSpeed", 8f, 1f, 25f));
        }

        public override string Id => "telekinesis";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public FloatOption Range { get; }

        public FloatOption HoldDistance { get; }

        public FloatOption PullSpeed { get; }

        public override void Tick()
        {
            if (!IsActive)
            {
                return;
            }

            var camera = GameState.ActiveCamera;
            if (!(bool)camera || !(bool)Server.Instance || !GameState.TryGetLocalPlayer(out _))
            {
                Release();
                return;
            }

            var view = camera.transform;
            if (!CanHold(_grabbed))
            {
                Release();
                Grab(FindCandidate(view));
            }

            if (!CanHold(_grabbed) || !TryClaim(_grabbed))
            {
                return;
            }

            Steer(view);
        }

        protected override void OnDeactivated()
        {
            Release();
        }

        private static bool CanHold(Item item)
        {
            if (!(bool)item || item.IsDeinitializing || item.IsInInventory || item.HasPlayerHolder || (bool)item.BirdHolder)
            {
                return false;
            }

            if (!(bool)item.Rig || !(bool)item.RigidbodySync)
            {
                return false;
            }

            var creature = item.Creature;
            if (!(bool)creature)
            {
                return true;
            }

            return creature.BossType == BossType.None || (creature.BossType == BossType.Mini && creature.IsDead);
        }

        private static bool TryClaim(Item item)
        {
            var sync = item.RigidbodySync;
            if (!sync.IsSimulatedLocal)
            {
                sync.StartSimulateLocal();
            }

            return sync.IsSimulatedLocal;
        }

        private Item FindCandidate(Transform view)
        {
            var hitCount = Physics.SphereCastNonAlloc(
                view.position,
                AimRadius,
                view.forward,
                AimHits,
                Range.Value,
                GameInfo.ItemLayer);

            Item closest = null;
            var closestDistance = float.MaxValue;

            for (var index = 0; index < hitCount; index++)
            {
                var hit = AimHits[index];
                if (hit.distance >= closestDistance)
                {
                    continue;
                }

                var item = ItemManager.Get(hit.collider);
                if (!CanHold(item))
                {
                    continue;
                }

                closest = item;
                closestDistance = hit.distance;
            }

            return closest;
        }

        private void Grab(Item candidate)
        {
            if (!(bool)candidate || !TryClaim(candidate))
            {
                return;
            }

            _grabbed = candidate;
            _grabbedUsedGravity = candidate.Rig.useGravity;
            candidate.Rig.useGravity = false;
        }

        private void Steer(Transform view)
        {
            var rig = _grabbed.Rig;
            var holdPoint = view.position + (view.forward * HoldDistance.Value);
            var offset = holdPoint - rig.worldCenterOfMass;

            rig.linearVelocity = Vector3.ClampMagnitude(offset * SteerGain, PullSpeed.Value);
            rig.angularVelocity = Vector3.zero;
        }

        private void Release()
        {
            var item = _grabbed;
            _grabbed = null;

            if (!(bool)item)
            {
                return;
            }

            if ((bool)item.Rig)
            {
                item.Rig.useGravity = _grabbedUsedGravity;
            }

            if ((bool)item.RigidbodySync && item.RigidbodySync.IsSimulatedLocal && (bool)Server.Instance)
            {
                Server.Instance.HandOverItemSimulation(item);
            }
        }
    }
}
