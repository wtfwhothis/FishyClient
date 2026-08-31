using FishyClient.Core;
using UnityEngine;

namespace FishyClient.Features.Player.SilentAim
{
    internal static class SilentShot
    {
        internal static bool TryResolveAimPoint(global::Player owner, bool isLocal, bool fromNpc, out Vector3 aimPoint)
        {
            aimPoint = Vector3.zero;

            if (!isLocal || fromNpc)
            {
                return false;
            }

            var feature = FeatureRegistry.Resolve<SilentAimFeature>();
            if (feature == null || !feature.IsActive)
            {
                return false;
            }

            if (!GameState.TryGetLocalPlayer(out var local) || !(bool)owner || owner != local)
            {
                return false;
            }

            return AimTargets.TryResolve(
                feature.Target.Index,
                feature.MaxDistance.Value,
                feature.FieldOfView.Value,
                feature.VisibleOnly.Value,
                out aimPoint);
        }

        internal static Vector3 Redirect(Vector3 firePosition, Vector3 aimPoint, Vector3 velocity)
        {
            var offset = aimPoint - firePosition;
            if (offset.sqrMagnitude <= Mathf.Epsilon)
            {
                return velocity;
            }

            return offset.normalized * velocity.magnitude;
        }
    }
}
