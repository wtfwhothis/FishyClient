using FishNet;
using FishyClient.Core;
using FishyClient.Localization;
using FishyClient.Options;
using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Fun.ProjectileStorm
{
    public sealed class ProjectileStormFeature : Feature
    {
        private static readonly AccessTools.FieldRef<Weapon, WeaponInfo> HeldWeaponInfo =
            AccessTools.FieldRefAccess<Weapon, WeaponInfo>("_weaponInfo");

        private static readonly AccessTools.FieldRef<Weapon, float> HeldProjectileSpeed =
            AccessTools.FieldRefAccess<Weapon, float>("_projSpeed");

        public ProjectileStormFeature()
            : base(true)
        {
            Count = Register(new IntOption("count", 10, 1, 50));

            Spread = Register(new FloatOption("spread", 30f, 0f, 180f));
            Spread.Suffix = "deg";

            Fire = Register(new CommandOption("fire", ExecuteFire));
            Fire.EnabledWhen = () => GameState.IsInGame;
        }

        public override string Id => "projectileStorm";

        public override FeatureCategory Category => FeatureCategory.Fun;

        public override bool IsToggleable => false;

        public IntOption Count { get; }

        public FloatOption Spread { get; }

        public CommandOption Fire { get; }

        private void ExecuteFire()
        {
            var timeManager = InstanceFinder.TimeManager;
            if (!(bool)Server.Instance
                || !(bool)ProjectileManager.Instance
                || !(bool)timeManager
                || !GameState.TryGetLocalPlayer(out var local))
            {
                Notifier.Push(Strings.Get("notify.noPlayer"), NotificationKind.Warning);
                return;
            }

            if (!TryResolveWeapon(local, out var info, out var firePoint, out var speed))
            {
                Notifier.Push(Strings.Get("notify.noWeaponHeld"), NotificationKind.Warning);
                return;
            }

            var velocities = BuildVelocities(firePoint.forward, speed);
            ProjectileManager.Instance.AddProjectiles(local, info, isLocal: true, firePoint.position, velocities);

            Notifier.Push(Strings.Format("notify.projectilesFired", velocities.Length), NotificationKind.Success);
        }

        private Vector3[] BuildVelocities(Vector3 forward, float speed)
        {
            var velocities = new Vector3[Count.Value];
            for (var index = 0; index < velocities.Length; index++)
            {
                var deviation = Vector3.ClampMagnitude(
                    new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)),
                    1f);

                velocities[index] = Quaternion.Euler(deviation * Spread.Value) * forward * speed;
            }

            return velocities;
        }

        private static bool TryResolveWeapon(
            global::Player local,
            out WeaponInfo info,
            out Transform firePoint,
            out float speed)
        {
            info = null;
            firePoint = null;
            speed = 0f;

            var weapon = (bool)local.Holding ? local.Holding.HeldItem as Weapon : null;
            if (!(bool)weapon || !(bool)weapon.Attachments)
            {
                return false;
            }

            info = HeldWeaponInfo(weapon);
            firePoint = weapon.Attachments.FirePoint;
            speed = HeldProjectileSpeed(weapon);

            return info != null && (bool)firePoint && speed > 0f;
        }
    }
}
