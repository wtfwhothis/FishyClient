using System.Collections.Generic;
using FishyClient.Core;
using FishyClient.Features.Online;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.World.SeagullSnatch
{
    public sealed class SeagullSnatchFeature : Feature
    {
        private const float LineOfSightMargin = 0.15f;
        private const float RequiredCeilingClearance = 10f;

        private static readonly AccessTools.FieldRef<BirdManager, List<Bird>> Flock =
            AccessTools.FieldRefAccess<BirdManager, List<Bird>>("_flyingBirds");

        private readonly List<global::Player> _targets = new List<global::Player>();

        public SeagullSnatchFeature()
            : base(true)
        {
            Target = Register(new DynamicChoiceOption("target", PlayerTargets.CurrentLabels));
            SnatchCorpse = Register(new CommandOption("snatchCorpse", ExecuteSnatchCorpse));
            SnatchHeldItem = Register(new CommandOption("snatchHeldItem", ExecuteSnatchHeldItem));

            SnatchCorpse.EnabledWhen = () => Target.Index != PlayerTargets.EveryoneIndex;
            SnatchHeldItem.EnabledWhen = () => Target.Index != PlayerTargets.EveryoneIndex;
        }

        public override string Id => "seagullSnatch";

        public override FeatureCategory Category => FeatureCategory.World;

        public override FeatureScope Scope => FeatureScope.Host;

        public override bool IsToggleable => false;

        public DynamicChoiceOption Target { get; }

        public CommandOption SnatchCorpse { get; }

        public CommandOption SnatchHeldItem { get; }

        private void ExecuteSnatchCorpse()
        {
            if (!TryResolveTarget(out var target))
            {
                return;
            }

            if (!(bool)target.Dying || !(bool)target.Dying.DeadPlayer)
            {
                Notifier.Push(Strings.Get("notify.targetNotDead"), NotificationKind.Warning);
                return;
            }

            Dispatch(target.Dying.DeadPlayer);
        }

        private void ExecuteSnatchHeldItem()
        {
            if (!TryResolveTarget(out var target))
            {
                return;
            }

            if (!(bool)target.Holding || !(bool)target.Holding.HeldItem)
            {
                Notifier.Push(Strings.Get("notify.noHeldItem"), NotificationKind.Warning);
                return;
            }

            Dispatch(target.Holding.HeldItem);
        }

        private bool TryResolveTarget(out global::Player target)
        {
            target = null;

            if (!GameState.IsHost)
            {
                Notifier.Push(Strings.Get("notify.hostRequired"), NotificationKind.Warning);
                return false;
            }

            PlayerTargets.Resolve(Target.Index, includeSelf: true, _targets);
            if (_targets.Count == 0 || !(bool)_targets[0])
            {
                Notifier.Push(Strings.Get("notify.noTargets"), NotificationKind.Warning);
                return false;
            }

            target = _targets[0];
            return true;
        }

        private static void Dispatch(Item cargo)
        {
            var bird = FindReachingBird(cargo);
            if (!(bool)bird)
            {
                Notifier.Push(Strings.Get("notify.noSeagull"), NotificationKind.Warning);
                return;
            }

            if (cargo.HasPlayerHolder)
            {
                cargo.SetSyncedHolder(null);
                cargo.Drop();
            }

            bird.SetAttackingFood(cargo);
            Notifier.Push(Strings.Get("notify.seagullSent"), NotificationKind.Success);
        }

        private static Bird FindReachingBird(Item cargo)
        {
            if (!(bool)BirdManager.Instance
                || cargo.IsDeinitializing
                || !cargo.IsInteractable
                || (bool)cargo.BirdHolder)
            {
                return null;
            }

            var cargoPosition = cargo.transform.position;
            if (Physics.Raycast(cargoPosition, Vector3.up, RequiredCeilingClearance, GameInfo.LevelLayer))
            {
                return null;
            }

            var flock = Flock(BirdManager.Instance);
            Bird nearest = null;
            var nearestDistance = float.MaxValue;

            for (var index = 0; index < flock.Count; index++)
            {
                var bird = flock[index];
                if (!(bool)bird || bird.IsDead || (bool)bird.CaughtItem)
                {
                    continue;
                }

                var birdPosition = bird.transform.position;
                var toCargo = cargoPosition - birdPosition;
                var distance = toCargo.sqrMagnitude;
                if (distance >= nearestDistance)
                {
                    continue;
                }

                if (Physics.Raycast(birdPosition, toCargo, toCargo.magnitude - LineOfSightMargin, GameInfo.LevelLayer))
                {
                    continue;
                }

                nearest = bird;
                nearestDistance = distance;
            }

            return nearest;
        }
    }
}
