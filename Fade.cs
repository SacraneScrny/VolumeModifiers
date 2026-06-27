using UnityEngine;

namespace VolumeModifiers
{
    /// <summary>Evaluates the normalized [0..1] progress curve for a <see cref="FadeType"/>.</summary>
    public static class Fade
    {
        /// <summary>
        /// Evaluates <paramref name="type"/> at normalized time <paramref name="t01"/> (clamped to [0,1]).
        /// <see cref="FadeType.None"/> returns 1 for any t > 0, i.e. an instant step.
        /// </summary>
        public static float Evaluate(FadeType type, float t01)
        {
            var t = Mathf.Clamp01(t01);
            switch (type)
            {
                case FadeType.None:
                    return t > 0f ? 1f : 0f;
                case FadeType.Linear:
                    return t;
                case FadeType.EaseIn:
                    return t * t;
                case FadeType.EaseOut:
                    return 1f - (1f - t) * (1f - t);
                case FadeType.EaseInOut:
                    return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
                default:
                    return t;
            }
        }
    }
}
