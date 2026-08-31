using System.Collections.Generic;
using FishyClient.Core;
using UnityEngine;

namespace FishyClient.Features.Player
{
    internal static class AimTargets
    {
        public const int FishIndex = 0;
        public const int PlayersIndex = 1;

        private const float RefreshInterval = 1f;
        private const float LineOfSightMargin = 0.2f;

        private static readonly List<Creature> Candidates = new List<Creature>();
        private static readonly HashSet<Creature> Unique = new HashSet<Creature>();

        private static float _nextRefreshTime;

        internal static bool TryResolve(
            int targetKind,
            float maxDistance,
            float coneDegrees,
            bool requireLineOfSight,
            out Vector3 aimPoint)
        {
            aimPoint = Vector3.zero;

            var camera = GameState.ActiveCamera;
            if (!(bool)camera)
            {
                return false;
            }

            var view = camera.transform;
            var origin = view.position;
            var forward = view.forward;
            var maxSqrDistance = maxDistance * maxDistance;
            var bestAlignment = Mathf.Cos(Mathf.Clamp(coneDegrees, 0f, 180f) * 0.5f * Mathf.Deg2Rad);
            var found = false;

            if (targetKind != PlayersIndex)
            {
                RefreshCandidates();

                for (var index = 0; index < Candidates.Count; index++)
                {
                    var creature = Candidates[index];
                    if (!IsHuntable(creature))
                    {
                        continue;
                    }

                    var point = PointOn(creature);
                    if (!TryAlignment(point, origin, forward, maxSqrDistance, out var alignment) ||
                        alignment <= bestAlignment ||
                        (requireLineOfSight && !HasLineOfSight(origin, point)))
                    {
                        continue;
                    }

                    bestAlignment = alignment;
                    aimPoint = point;
                    found = true;
                }
            }

            if (targetKind != FishIndex)
            {
                var players = GameState.Players;
                var local = GameState.LocalPlayer;

                for (var index = 0; index < players.Count; index++)
                {
                    var player = players[index];
                    if (!IsHuntable(player, local))
                    {
                        continue;
                    }

                    var point = PointOn(player);
                    if (!TryAlignment(point, origin, forward, maxSqrDistance, out var alignment) ||
                        alignment <= bestAlignment ||
                        (requireLineOfSight && !HasLineOfSight(origin, point)))
                    {
                        continue;
                    }

                    bestAlignment = alignment;
                    aimPoint = point;
                    found = true;
                }
            }

            return found;
        }

        private static void RefreshCandidates()
        {
            if (Time.unscaledTime < _nextRefreshTime)
            {
                return;
            }

            _nextRefreshTime = Time.unscaledTime + RefreshInterval;
            Candidates.Clear();
            Unique.Clear();

            foreach (var item in ItemManager.Items.Values)
            {
                var creature = (bool)item ? item.Creature : null;
                if (!(bool)creature || !Unique.Add(creature))
                {
                    continue;
                }

                Candidates.Add(creature);
            }
        }

        private static bool TryAlignment(
            Vector3 point,
            Vector3 origin,
            Vector3 forward,
            float maxSqrDistance,
            out float alignment)
        {
            alignment = -1f;

            var offset = point - origin;
            var sqrDistance = offset.sqrMagnitude;
            if (sqrDistance <= Mathf.Epsilon || sqrDistance > maxSqrDistance)
            {
                return false;
            }

            alignment = Vector3.Dot(forward, offset) / Mathf.Sqrt(sqrDistance);
            return true;
        }

        private static bool HasLineOfSight(Vector3 origin, Vector3 point)
        {
            var offset = point - origin;
            var distance = offset.magnitude;
            if (distance <= LineOfSightMargin)
            {
                return true;
            }

            return !Physics.Raycast(
                origin,
                offset / distance,
                distance - LineOfSightMargin,
                GameInfo.LevelLayer,
                QueryTriggerInteraction.Ignore);
        }

        private static bool IsHuntable(Creature creature)
        {
            if (!(bool)creature || !creature.isActiveAndEnabled || creature.IsDeinitializing)
            {
                return false;
            }

            return !creature.IsDead;
        }

        private static bool IsHuntable(global::Player player, global::Player local)
        {
            if (!(bool)player || player == local || !(bool)player.Transform)
            {
                return false;
            }

            return (bool)player.Dying && !player.Dying.IsDead;
        }

        private static Vector3 PointOn(Creature creature)
        {
            if (creature.HeadPos > 0f)
            {
                return creature.transform.TransformPoint(new Vector3(0f, 0f, creature.HeadPos));
            }

            return (bool)creature.Rig ? creature.Rig.worldCenterOfMass : creature.transform.position;
        }

        private static Vector3 PointOn(global::Player player)
        {
            if ((bool)player.Body && (bool)player.Body.Head)
            {
                return player.Body.Head.position;
            }

            return (bool)player.CamObject ? player.CamObject.position : player.Transform.position;
        }
    }
}
