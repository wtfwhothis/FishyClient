using FishyClient.Core;
using HarmonyLib;

namespace FishyClient.Features.Fishing.FightAssist
{
    [HarmonyPatch(typeof(Fish), "UpdateMovement")]
    internal static class FishStrugglePatch
    {
        private static readonly AccessTools.FieldRef<Fish, float> RotationForceRef =
            AccessTools.FieldRefAccess<Fish, float>("_rotForce");

        private static void Prefix(Fish __instance, out float? __state)
        {
            var feature = FeatureRegistry.Resolve<FightAssistFeature>();
            if (feature == null || !feature.IsActive)
            {
                __state = null;
                return;
            }

            var rotationForce = RotationForceRef(__instance);
            __state = rotationForce;
            RotationForceRef(__instance) = rotationForce * feature.StruggleMultiplier.Value;
        }

        private static void Postfix(Fish __instance, float? __state)
        {
            if (!__state.HasValue)
            {
                return;
            }

            RotationForceRef(__instance) = __state.Value;
        }
    }
}
