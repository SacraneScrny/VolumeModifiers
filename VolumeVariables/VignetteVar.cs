using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="Vignette"/> override.</summary>
    [System.Serializable]
    public struct VignetteVar : IVolumeVariable<VignetteVar, Vignette>
    {
        public Color color;
        public Vector2 center;
        public float intensity;
        public float smoothness;
        public float roundness;

        public VignetteVar(Vignette c)
        {
            color = c.color.value;
            center = c.center.value;
            intensity = c.intensity.value;
            smoothness = c.smoothness.value;
            roundness = c.roundness.value;
        }

        public VignetteVar Add(VignetteVar v) => new()
        {
            color = color + v.color,
            center = center + v.center,
            intensity = intensity + v.intensity,
            smoothness = smoothness + v.smoothness,
            roundness = roundness + v.roundness,
        };

        public VignetteVar Multiply(VignetteVar v) => new()
        {
            color = color * v.color,
            center = Vector2.Scale(center, v.center),
            intensity = intensity * v.intensity,
            smoothness = smoothness * v.smoothness,
            roundness = roundness * v.roundness,
        };

        public VignetteVar Scale(float t) => new()
        {
            color = color * t,
            center = center * t,
            intensity = intensity * t,
            smoothness = smoothness * t,
            roundness = roundness * t,
        };

        public void Apply(Vignette c)
        {
            c.color.value = color;
            c.center.value = center;
            c.intensity.value = intensity;
            c.smoothness.value = smoothness;
            c.roundness.value = roundness;
        }
    }
}
