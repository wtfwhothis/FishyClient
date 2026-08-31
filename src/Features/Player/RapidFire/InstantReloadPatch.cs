using HarmonyLib;
using UnityEngine;

namespace FishyClient.Features.Player.RapidFire
{
    [HarmonyPatch(typeof(Weapon), "LocalReload")]
    internal static class InstantReloadPatch
    {
        private const string IdleAnimation = "Idle";

        private static readonly AccessTools.FieldRef<Weapon, int> Ammo =
            AccessTools.FieldRefAccess<Weapon, int>("<Ammo>k__BackingField");

        private static readonly AccessTools.FieldRef<Weapon, bool> IsReloading =
            AccessTools.FieldRefAccess<Weapon, bool>("_isReloading");

        private static readonly AccessTools.FieldRef<Weapon, bool> QueueReload =
            AccessTools.FieldRefAccess<Weapon, bool>("_queueReload");

        private static readonly AccessTools.FieldRef<Weapon, bool> ReloadAmmoRefilled =
            AccessTools.FieldRefAccess<Weapon, bool>("_reloadAmmoRefilled");

        private static readonly AccessTools.FieldRef<Weapon, bool> HasCoolDown =
            AccessTools.FieldRefAccess<Weapon, bool>("_hasCoolDown");

        private static readonly AccessTools.FieldRef<Tool, Animation> Anim =
            AccessTools.FieldRefAccess<Tool, Animation>("_anim");

        private static void Postfix(Weapon __instance)
        {
            var feature = LocalWeapon.ResolveFor(__instance);
            if (feature == null || !feature.InstantReload.Value)
            {
                return;
            }

            Ammo(__instance) = __instance.Attachments.AmmoPerMag;
            ReloadAmmoRefilled(__instance) = true;
            IsReloading(__instance) = false;
            QueueReload(__instance) = false;
            HasCoolDown(__instance) = false;

            var anim = Anim(__instance);
            if (!(bool)anim)
            {
                return;
            }

            anim.Stop();
            anim.Play(IdleAnimation);
        }
    }
}
