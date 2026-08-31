using UnityEngine;

namespace FishyClient.Features.Online.SpawnColours
{
    internal static class PaletteColour
    {
        private const int PaletteSize = 32;
        private const float PixelSize = 1f / PaletteSize;
        private const float HalfPixel = PixelSize * 0.5f;

        private static readonly float[] ShadeRows =
        {
            0.2f, 0.23f, 0.45f, 0.48f, 0.7f, 0.73f, 0.95f, 0.98f,
        };

        public static Vector3 Randomised()
        {
            return Build(Random.value, ShadeRows[Random.Range(0, ShadeRows.Length)]);
        }

        public static Vector3 FromHex(string text, Vector3 fallback)
        {
            if (!TryParse(text, out var colour))
            {
                return fallback;
            }

            Color.RGBToHSV(colour, out var hue, out _, out var brightness);
            var row = ShadeRows[Mathf.Clamp(
                Mathf.RoundToInt(brightness * (ShadeRows.Length - 1)),
                0,
                ShadeRows.Length - 1)];

            return Build(hue, row);
        }

        private static Vector3 Build(float hue, float row)
        {
            var column = Mathf.Clamp(hue, 0f, 1f - PixelSize);
            column = Mathf.Floor(column * PaletteSize) / PaletteSize + HalfPixel;
            return new Vector3(column, row, 1f);
        }

        private static bool TryParse(string text, out Color colour)
        {
            colour = Color.white;

            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            var candidate = text.Trim();
            if (candidate.Length == 0)
            {
                return false;
            }

            if (candidate[0] != '#')
            {
                candidate = "#" + candidate;
            }

            return ColorUtility.TryParseHtmlString(candidate, out colour);
        }
    }
}
