using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace FishyClient.Core
{
    public static class FeatureRegistry
    {
        private static readonly Dictionary<Type, Feature> ByType = new Dictionary<Type, Feature>();
        private static readonly List<Feature> Ordered = new List<Feature>();

        public static IReadOnlyList<Feature> All => Ordered;

        public static void DiscoverAndRegister(Assembly assembly)
        {
            var featureTypes = assembly.GetTypes()
                .Where(type => typeof(Feature).IsAssignableFrom(type) && !type.IsAbstract)
                .OrderBy(type => type.Name);

            foreach (var type in featureTypes)
            {
                var feature = (Feature)Activator.CreateInstance(type);
                feature.BindOwnership();
                ByType[type] = feature;
                Ordered.Add(feature);
            }

            foreach (var feature in Ordered)
            {
                feature.OnInitialized();
            }
        }

        public static T Resolve<T>()
            where T : Feature
        {
            return ByType.TryGetValue(typeof(T), out var feature) ? (T)feature : null;
        }

        public static bool IsActive<T>()
            where T : Feature
        {
            var feature = Resolve<T>();
            return feature != null && feature.IsActive;
        }

        public static IEnumerable<Feature> InCategory(FeatureCategory category)
        {
            return Ordered.Where(feature => feature.Category == category);
        }

        public static void TickAll()
        {
            for (var index = 0; index < Ordered.Count; index++)
            {
                Ordered[index].Tick();
            }
        }

        public static void DrawOverlays()
        {
            for (var index = 0; index < Ordered.Count; index++)
            {
                if (Ordered[index].IsActive)
                {
                    Ordered[index].DrawOverlay();
                }
            }
        }
    }
}
