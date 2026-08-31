using UnityEngine;

namespace FishyClient.Ui.Animation
{
    public static class Easing
    {
        public static float OutCubic(float value)
        {
            var inverted = 1f - Mathf.Clamp01(value);
            return 1f - inverted * inverted * inverted;
        }

        public static float OutBack(float value)
        {
            const float overshoot = 1.70158f;
            var inverted = Mathf.Clamp01(value) - 1f;
            return 1f + (overshoot + 1f) * inverted * inverted * inverted + overshoot * inverted * inverted;
        }

        public static float InOutQuad(float value)
        {
            var clamped = Mathf.Clamp01(value);
            return clamped < 0.5f
                ? 2f * clamped * clamped
                : 1f - Mathf.Pow(-2f * clamped + 2f, 2f) / 2f;
        }
    }
}
