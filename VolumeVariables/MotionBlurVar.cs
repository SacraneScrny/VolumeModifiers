using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>
    /// Additive/multiplicative snapshot of a <see cref="MotionBlur"/> override.
    /// <c>mode</c> and <c>quality</c> are enums copied from the last-applied offset on
    /// <see cref="Apply"/>; only <c>intensity</c> and <c>clamp</c> are numerically blended.
    /// </summary>
    [System.Serializable]
    public struct MotionBlurVar : IVolumeVariable<MotionBlurVar, MotionBlur>
    {
        public MotionBlurMode mode;
        public MotionBlurQuality quality;
        public float intensity;
        public float clamp;

        public MotionBlurVar(MotionBlur c)
        {
            mode = c.mode.value;
            quality = c.quality.value;
            intensity = c.intensity.value;
            clamp = c.clamp.value;
        }

        public MotionBlurVar Add(MotionBlurVar v) => new()
        {
            mode = v.mode,
            quality = v.quality,
            intensity = intensity + v.intensity,
            clamp = clamp + v.clamp,
        };

        public MotionBlurVar Multiply(MotionBlurVar v) => new()
        {
            mode = v.mode,
            quality = v.quality,
            intensity = intensity * v.intensity,
            clamp = clamp * v.clamp,
        };

        public MotionBlurVar Scale(float t) => new()
        {
            mode = mode,
            quality = quality,
            intensity = intensity * t,
            clamp = clamp * t,
        };

        public void Apply(MotionBlur c)
        {
            c.mode.value = mode;
            c.quality.value = quality;
            c.intensity.value = intensity;
            c.clamp.value = clamp;
        }
    }
}
