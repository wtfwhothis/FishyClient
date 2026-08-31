using UnityEngine;

namespace FishyClient.Ui.Animation
{
    public sealed class AnimatedValue
    {
        private readonly float _speed;

        public AnimatedValue(float initial = 0f, float speed = 14f)
        {
            Current = initial;
            Target = initial;
            _speed = speed;
        }

        public float Current { get; private set; }

        public float Target { get; set; }

        public bool IsSettled => Mathf.Abs(Current - Target) < 0.001f;

        public void Tick(float delta)
        {
            if (IsSettled)
            {
                Current = Target;
                return;
            }

            Current = Mathf.Lerp(Current, Target, 1f - Mathf.Exp(-_speed * delta));
        }

        public void Snap(float value)
        {
            Current = value;
            Target = value;
        }
    }
}
