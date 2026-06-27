using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="Bloom"/> override.</summary>
    [System.Serializable]
    public struct BloomVar : IVolumeVariable<BloomVar, Bloom>
    {
        public float threshold;
        public float intensity;
        public float scatter;
        public float clamp;
        public Color tint;
        public float dirtIntensity;

        public BloomVar(Bloom c)
        {
            threshold = c.threshold.value;
            intensity = c.intensity.value;
            scatter = c.scatter.value;
            clamp = c.clamp.value;
            tint = c.tint.value;
            dirtIntensity = c.dirtIntensity.value;
        }

        public BloomVar Add(BloomVar v) => new()
        {
            threshold = threshold + v.threshold,
            intensity = intensity + v.intensity,
            scatter = scatter + v.scatter,
            clamp = clamp + v.clamp,
            tint = tint + v.tint,
            dirtIntensity = dirtIntensity + v.dirtIntensity,
        };

        public BloomVar Multiply(BloomVar v) => new()
        {
            threshold = threshold * v.threshold,
            intensity = intensity * v.intensity,
            scatter = scatter * v.scatter,
            clamp = clamp * v.clamp,
            tint = tint * v.tint,
            dirtIntensity = dirtIntensity * v.dirtIntensity,
        };

        public BloomVar Scale(float t) => new()
        {
            threshold = threshold * t,
            intensity = intensity * t,
            scatter = scatter * t,
            clamp = clamp * t,
            tint = tint * t,
            dirtIntensity = dirtIntensity * t,
        };

        public void Apply(Bloom c)
        {
            c.threshold.value = threshold;
            c.intensity.value = intensity;
            c.scatter.value = scatter;
            c.clamp.value = clamp;
            c.tint.value = tint;
            c.dirtIntensity.value = dirtIntensity;
        }
    }
}
