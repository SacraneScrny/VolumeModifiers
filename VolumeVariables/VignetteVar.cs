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

        public VignetteVar(Vignette c)
        {
            color = c.color.value;
            center = c.center.value;
            intensity = c.intensity.value;
            smoothness = c.smoothness.value;
        }

        public VignetteVar Add(VignetteVar v) => new()
        {
            color = color + v.color,
            center = center + v.center,
            intensity = intensity + v.intensity,
            smoothness = smoothness + v.smoothness,
        };

        public VignetteVar Multiply(VignetteVar v) => new()
        {
            color = color * v.color,
            center = Vector2.Scale(center, v.center),
            intensity = intensity * v.intensity,
            smoothness = smoothness * v.smoothness,
        };

        public VignetteVar Scale(float t) => new()
        {
            color = color * t,
            center = center * t,
            intensity = intensity * t,
            smoothness = smoothness * t,
        };

        public void Apply(Vignette c)
        {
            c.color.value = color;
            c.center.value = center;
            c.intensity.value = intensity;
            c.smoothness.value = smoothness;
        }
    }
}
