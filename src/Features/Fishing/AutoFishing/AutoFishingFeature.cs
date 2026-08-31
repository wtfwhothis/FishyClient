using FishyClient.Core;
using FishyClient.Options;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FishyClient.Features.Fishing.AutoFishing
{
    public sealed class AutoFishingFeature : Feature
    {
        private const float FullPullBack = 0.99f;
        private const float MaxPullBackSeconds = 3f;
        private const float MaxSettleSeconds = 6f;

        private FishingRod _rod;
        private Item _detached;
        private Stage _stage;
        private float _stageStartedAt;
        private float _recastAt;

        public AutoFishingFeature()
        {
            AutoReel = Register(new BoolOption("autoReel", true));
            AutoRecast = Register(new BoolOption("autoRecast", true));
            RecastDelay = Register(new FloatOption("recastDelay", 1.5f, 0.5f, 6f) { Suffix = "s" });
        }

        public override string Id => "autoFishing";

        public override FeatureCategory Category => FeatureCategory.Fishing;

        public BoolOption AutoReel { get; }

        public BoolOption AutoRecast { get; }

        public FloatOption RecastDelay { get; }

        public override void Tick()
        {
            if (!IsActive || !GameState.TryGetLocalPlayer(out var local))
            {
                Disengage();
                return;
            }

            var rod = ResolveHeldRod(local);
            if (!(bool)rod || rod.Holder != local)
            {
                Disengage();
                return;
            }

            if (rod != _rod)
            {
                Disengage();
                _rod = rod;
                ScheduleRecast();
            }

            var bait = rod.Bait;
            if (local.BlockInputs || !(bool)bait)
            {
                return;
            }

            switch (_stage)
            {
                case Stage.PullingBack:
                    TickPullBack(rod, bait);
                    break;
                case Stage.Settling:
                    TickSettle(rod, bait);
                    break;
                case Stage.Retrieving:
                    TickRetrieve(rod, bait);
                    break;
                default:
                    TickIdle(rod, bait);
                    break;
            }
        }

        protected override void OnDeactivated()
        {
            Disengage();
        }

        private static FishingRod ResolveHeldRod(global::Player local)
        {
            var holding = local.Holding;
            if (!(bool)holding)
            {
                return null;
            }

            var held = holding.HeldItem;
            return (bool)held ? held.FishingRod : null;
        }

        private static void StartReeling(FishingRod rod)
        {
            if (RodState.IsReelingIn(rod))
            {
                return;
            }

            rod.PrimaryInput(default(InputAction.CallbackContext));
        }

        private static void StopReeling(FishingRod rod)
        {
            if (!RodState.IsReelingIn(rod))
            {
                return;
            }

            rod.PrimaryInputCancel(default(InputAction.CallbackContext));
        }

        private void TickIdle(FishingRod rod, Bait bait)
        {
            if (HasCatch(bait))
            {
                if (!AutoReel.Value)
                {
                    StopReeling(rod);
                    return;
                }

                if (RodState.HasLineOut(rod))
                {
                    EnterStage(Stage.Retrieving);
                    return;
                }

                DetachCatch(rod, bait);
                return;
            }

            if (!AutoRecast.Value)
            {
                StopReeling(rod);
                return;
            }

            if (RodState.HasLineOut(rod))
            {
                EnterStage(Stage.Settling);
                return;
            }

            if (RodState.IsPullingBack(rod))
            {
                EnterStage(Stage.PullingBack);
                return;
            }

            StopReeling(rod);
            if (Time.time < _recastAt)
            {
                return;
            }

            BeginCast(rod);
        }

        private void TickPullBack(FishingRod rod, Bait bait)
        {
            if (HasCatch(bait) || !RodState.IsPullingBack(rod))
            {
                EnterStage(Stage.Idle);
                ScheduleRecast();
                return;
            }

            var charged = RodState.PullBackAmount(rod) >= FullPullBack;
            if (!charged && Time.time - _stageStartedAt < MaxPullBackSeconds)
            {
                return;
            }

            rod.SecondaryInputCanceled(default(InputAction.CallbackContext));
            EnterStage(Stage.Settling);
        }

        private void TickSettle(FishingRod rod, Bait bait)
        {
            if (HasCatch(bait))
            {
                EnterStage(AutoReel.Value ? Stage.Retrieving : Stage.Idle);
                return;
            }

            if (!AutoRecast.Value)
            {
                EnterStage(Stage.Idle);
                return;
            }

            if (!Bait.BaitsUnderWater.Contains(bait) && Time.time - _stageStartedAt < MaxSettleSeconds)
            {
                return;
            }

            EnterStage(Stage.Retrieving);
        }

        private void TickRetrieve(FishingRod rod, Bait bait)
        {
            var hasCatch = HasCatch(bait);
            if (hasCatch ? !AutoReel.Value : !AutoRecast.Value)
            {
                StopReeling(rod);
                EnterStage(Stage.Idle);
                return;
            }

            if (RodState.HasLineOut(rod))
            {
                StartReeling(rod);
                return;
            }

            StopReeling(rod);

            if (hasCatch)
            {
                DetachCatch(rod, bait);
                return;
            }

            EnterStage(Stage.Idle);
            ScheduleRecast();
        }

        private void BeginCast(FishingRod rod)
        {
            rod.SecondaryInput(default(InputAction.CallbackContext));

            if (RodState.IsPullingBack(rod))
            {
                EnterStage(Stage.PullingBack);
                return;
            }

            ScheduleRecast();
        }

        private void DetachCatch(FishingRod rod, Bait bait)
        {
            _detached = bait.ItemOnBait;
            rod.ReleaseItem(_detached);
            EnterStage(Stage.Idle);
            ScheduleRecast();
        }

        private bool HasCatch(Bait bait)
        {
            var item = bait.ItemOnBait;
            if (!(bool)item)
            {
                _detached = null;
                return false;
            }

            return item != _detached;
        }

        private void EnterStage(Stage stage)
        {
            _stage = stage;
            _stageStartedAt = Time.time;
        }

        private void ScheduleRecast()
        {
            _recastAt = Time.time + RecastDelay.Value;
        }

        private void Disengage()
        {
            var rod = _rod;
            _rod = null;
            _detached = null;
            _stage = Stage.Idle;

            if (!(bool)rod)
            {
                return;
            }

            StopReeling(rod);
            if (RodState.IsPullingBack(rod))
            {
                rod.SecondaryInputCanceled(default(InputAction.CallbackContext));
            }
        }

        private enum Stage
        {
            Idle,
            PullingBack,
            Settling,
            Retrieving,
        }
    }
}
