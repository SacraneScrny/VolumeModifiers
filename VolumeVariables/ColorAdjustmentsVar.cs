using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="ColorAdjustments"/> override.</summary>
    [System.Serializable]
    public struct ColorAdjustmentsVar : IVolumeVariable<ColorAdjustmentsVar, ColorAdjustments>
    {
        public float postExposure;
        public float contrast;
        public Color colorFilter;
        public float hueShift;
        public float saturation;

        public ColorAdjustmentsVar(ColorAdjustments c)
        {
            postExposure = c.postExposure.value;
            contrast = c.contrast.value;
            colorFilter = c.colorFilter.value;
            hueShift = c.hueShift.value;
            saturation = c.saturation.value;
        }

        public ColorAdjustmentsVar Add(ColorAdjustmentsVar v) => new()
        {
            postExposure = postExposure + v.postExposure,
            contrast = contrast + v.contrast,
            colorFilter = colorFilter + v.colorFilter,
            hueShift = hueShift + v.hueShift,
            saturation = saturation + v.saturation,
        };

        public ColorAdjustmentsVar Multiply(ColorAdjustmentsVar v) => new()
        {
            postExposure = postExposure * v.postExposure,
            contrast = contrast * v.contrast,
            colorFilter = colorFilter * v.colorFilter,
            hueShift = hueShift * v.hueShift,
            saturation = saturation * v.saturation,
        };

        public ColorAdjustmentsVar Scale(float t) => new()
        {
            postExposure = postExposure * t,
            contrast = contrast * t,
            colorFilter = colorFilter * t,
            hueShift = hueShift * t,
            saturation = saturation * t,
        };

        public void Apply(ColorAdjustments c)
        {
            c.postExposure.value = postExposure;
            c.contrast.value = contrast;
            c.colorFilter.value = colorFilter;
            c.hueShift.value = hueShift;
            c.saturation.value = saturation;
        }
    }
}
