using HarmonyLib;

namespace FishyClient.Features.Fishing.AutoFishing
{
    internal static class RodState
    {
        private static readonly AccessTools.FieldRef<FishingRod, int> LineLengthMulti =
            AccessTools.FieldRefAccess<FishingRod, int>("_curLineLengthMulti");

        private static readonly AccessTools.FieldRef<FishingRod, bool> ReelingIn =
            AccessTools.FieldRefAccess<FishingRod, bool>("_isReelingIn");

        private static readonly AccessTools.FieldRef<FishingRod, bool> ReelingOut =
            AccessTools.FieldRefAccess<FishingRod, bool>("_isReelingOut");

        private static readonly AccessTools.FieldRef<FishingRod, bool> PullingBack =
            AccessTools.FieldRefAccess<FishingRod, bool>("_isPullingBack");

        private static readonly AccessTools.FieldRef<FishingRod, float> RodRotation =
            AccessTools.FieldRefAccess<FishingRod, float>("_curRodRot");

        internal static bool IsReelingIn(FishingRod rod)
        {
            return ReelingIn(rod);
        }

        internal static bool IsPullingBack(FishingRod rod)
        {
            return PullingBack(rod);
        }

        internal static float PullBackAmount(FishingRod rod)
        {
            return RodRotation(rod);
        }

        internal static bool HasLineOut(FishingRod rod)
        {
            return ReelingOut(rod) || LineLengthMulti(rod) > 0;
        }
    }
}
