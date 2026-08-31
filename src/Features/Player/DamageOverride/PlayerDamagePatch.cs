using HarmonyLib;

namespace FishyClient.Features.Player.DamageOverride
{
    [HarmonyPatch(typeof(PlayerVitals), "LocalHit")]
    internal static class PlayerDamagePatch
    {
        private static void Prefix(global::Player playerWhoHit, ref int damage, bool rangedHit, bool fromNpc)
        {
            if (!rangedHit || fromNpc)
            {
                return;
            }

            var feature = LocalDamage.ResolveForShooter(playerWhoHit);
            if (feature == null || !feature.CreaturesOnly.Value)
            {
                return;
            }

            damage = feature.Reduce(damage);
        }
    }
}
