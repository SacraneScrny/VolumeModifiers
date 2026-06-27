using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="LensDistortion"/> override.</summary>
    [System.Serializable]
    public struct LensDistortionVar : IVolumeVariable<LensDistortionVar, LensDistortion>
    {
        public float intensity;
        public float xMultiplier;
        public float yMultiplier;
        public Vector2 center;
        public float scale;

        public LensDistortionVar(LensDistortion c)
        {
            intensity = c.intensity.value;
            xMultiplier = c.xMultiplier.value;
            yMultiplier = c.yMultiplier.value;
            center = c.center.value;
            scale = c.scale.value;
        }

        public LensDistortionVar Add(LensDistortionVar v) => new()
        {
            intensity = intensity + v.intensity,
            xMultiplier = xMultiplier + v.xMultiplier,
            yMultiplier = yMultiplier + v.yMultiplier,
            center = center + v.center,
            scale = scale + v.scale,
        };

        public LensDistortionVar Multiply(LensDistortionVar v) => new()
        {
            intensity = intensity * v.intensity,
            xMultiplier = xMultiplier * v.xMultiplier,
            yMultiplier = yMultiplier * v.yMultiplier,
            center = Vector2.Scale(center, v.center),
            scale = scale * v.scale,
        };

        public LensDistortionVar Scale(float t) => new()
        {
            intensity = intensity * t,
            xMultiplier = xMultiplier * t,
            yMultiplier = yMultiplier * t,
            center = center * t,
            scale = scale * t,
        };

        public void Apply(LensDistortion c)
        {
            c.intensity.value = intensity;
            c.xMultiplier.value = xMultiplier;
            c.yMultiplier.value = yMultiplier;
            c.center.value = center;
            c.scale.value = scale;
        }
    }
}
