using System.Collections.Generic;
using UnityEngine;

namespace FishyClient.Features.Visuals.Esp
{
    public sealed class EspBoundsSource
    {
        private static readonly List<Renderer> Scratch = new List<Renderer>();

        private readonly Renderer[] _renderers;
        private readonly Collider[] _colliders;

        private EspBoundsSource(Renderer[] renderers, Collider[] colliders)
        {
            _renderers = renderers;
            _colliders = colliders;
        }

        public static EspBoundsSource Resolve(Transform root)
        {
            if (!(bool)root)
            {
                return null;
            }

            var renderers = CollectRenderers(root);
            if (renderers != null)
            {
                return new EspBoundsSource(renderers, null);
            }

            var colliders = root.GetComponentsInChildren<Collider>();
            return colliders.Length == 0 ? null : new EspBoundsSource(null, colliders);
        }

        public bool TryGetWorldBounds(out Bounds bounds)
        {
            bounds = new Bounds();
            var found = false;

            if (_renderers != null)
            {
                for (var index = 0; index < _renderers.Length; index++)
                {
                    var renderer = _renderers[index];
                    if (!(bool)renderer || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    Merge(ref bounds, ref found, renderer.bounds);
                }
            }
            else
            {
                for (var index = 0; index < _colliders.Length; index++)
                {
                    var collider = _colliders[index];
                    if (!(bool)collider || !collider.enabled || !collider.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    Merge(ref bounds, ref found, collider.bounds);
                }
            }

            return found && bounds.extents.sqrMagnitude > 0.000001f;
        }

        private static Renderer[] CollectRenderers(Transform root)
        {
            Scratch.Clear();
            root.GetComponentsInChildren(Scratch);

            var kept = 0;
            for (var index = 0; index < Scratch.Count; index++)
            {
                var renderer = Scratch[index];
                if (IsSolid(renderer))
                {
                    Scratch[kept] = renderer;
                    kept++;
                }
            }

            if (kept == 0)
            {
                Scratch.Clear();
                return null;
            }

            var renderers = new Renderer[kept];
            for (var index = 0; index < kept; index++)
            {
                renderers[index] = Scratch[index];
            }

            Scratch.Clear();
            return renderers;
        }

        private static bool IsSolid(Renderer renderer)
        {
            return (bool)renderer && (renderer is MeshRenderer || renderer is SkinnedMeshRenderer);
        }

        private static void Merge(ref Bounds bounds, ref bool found, Bounds candidate)
        {
            if (found)
            {
                bounds.Encapsulate(candidate);
                return;
            }

            bounds = candidate;
            found = true;
        }
    }
}
