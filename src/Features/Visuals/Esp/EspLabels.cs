using UnityEngine;

namespace FishyClient.Features.Visuals.Esp
{
    public static class EspLabels
    {
        private const int MaxMetres = 500;

        private static readonly string[] Metres = new string[MaxMetres + 1];

        public static string Distance(float distance)
        {
            var metres = Mathf.Clamp(Mathf.RoundToInt(distance), 0, MaxMetres);
            return Metres[metres] ?? (Metres[metres] = metres + "m");
        }

        public static string Health(int current, int maximum)
        {
            return Mathf.Max(0, current) + " / " + maximum;
        }
    }
}
