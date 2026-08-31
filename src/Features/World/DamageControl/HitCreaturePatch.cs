using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.World.DamageControl
{
    [HarmonyPatch(typeof(Server), "HitCreature")]
    internal static class HitCreaturePatch
    {
        private static void Prefix(Creature creature, ref int damage)
        {
            var feature = FeatureRegistry.Resolve<DamageControlFeature>();
            if (feature == null || !feature.IsActive)
            {
                return;
            }

            damage = feature.ResolveDamage(creature, damage);
        }
    }
}
