using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>
    /// Additive/multiplicative snapshot of a <see cref="DepthOfField"/> override.
    /// Only the numeric Gaussian/Bokeh fields are blended; <c>mode</c> is copied from the
    /// last-applied offset on <see cref="Apply"/> (enums don't have a sensible Add/Multiply).
    /// </summary>
    [System.Serializable]
    public struct DepthOfFieldVar : IVolumeVariable<DepthOfFieldVar, DepthOfField>
    {
        public DepthOfFieldMode mode;
        public float gaussianStart;
        public float gaussianEnd;
        public float gaussianMaxRadius;
        public bool highQualitySampling;
        public float focusDistance;
        public float aperture;
        public float focalLength;
        public int bladeCount;
        public float bladeCurvature;
        public float bladeRotation;

        public DepthOfFieldVar(DepthOfField c)
        {
            mode = c.mode.value;
            gaussianStart = c.gaussianStart.value;
            gaussianEnd = c.gaussianEnd.value;
            gaussianMaxRadius = c.gaussianMaxRadius.value;
            highQualitySampling = c.highQualitySampling.value;
            focusDistance = c.focusDistance.value;
            aperture = c.aperture.value;
            focalLength = c.focalLength.value;
            bladeCount = c.bladeCount.value;
            bladeCurvature = c.bladeCurvature.value;
            bladeRotation = c.bladeRotation.value;
        }

        public DepthOfFieldVar Add(DepthOfFieldVar v) => new()
        {
            mode = v.mode,
            gaussianStart = gaussianStart + v.gaussianStart,
            gaussianEnd = gaussianEnd + v.gaussianEnd,
            gaussianMaxRadius = gaussianMaxRadius + v.gaussianMaxRadius,
            highQualitySampling = v.highQualitySampling,
            focusDistance = focusDistance + v.focusDistance,
            aperture = aperture + v.aperture,
            focalLength = focalLength + v.focalLength,
            bladeCount = bladeCount + v.bladeCount,
            bladeCurvature = bladeCurvature + v.bladeCurvature,
            bladeRotation = bladeRotation + v.bladeRotation,
        };

        public DepthOfFieldVar Multiply(DepthOfFieldVar v) => new()
        {
            mode = v.mode,
            gaussianStart = gaussianStart * v.gaussianStart,
            gaussianEnd = gaussianEnd * v.gaussianEnd,
            gaussianMaxRadius = gaussianMaxRadius * v.gaussianMaxRadius,
            highQualitySampling = v.highQualitySampling,
            focusDistance = focusDistance * v.focusDistance,
            aperture = aperture * v.aperture,
            focalLength = focalLength * v.focalLength,
            bladeCount = bladeCount * v.bladeCount,
            bladeCurvature = bladeCurvature * v.bladeCurvature,
            bladeRotation = bladeRotation * v.bladeRotation,
        };

        public DepthOfFieldVar Scale(float t) => new()
        {
            mode = mode,
            gaussianStart = gaussianStart * t,
            gaussianEnd = gaussianEnd * t,
            gaussianMaxRadius = gaussianMaxRadius * t,
            highQualitySampling = highQualitySampling,
            focusDistance = focusDistance * t,
            aperture = aperture * t,
            focalLength = focalLength * t,
            bladeCount = bladeCount,
            bladeCurvature = bladeCurvature * t,
            bladeRotation = bladeRotation * t,
        };

        public void Apply(DepthOfField c)
        {
            c.mode.value = mode;
            c.gaussianStart.value = gaussianStart;
            c.gaussianEnd.value = gaussianEnd;
            c.gaussianMaxRadius.value = gaussianMaxRadius;
            c.highQualitySampling.value = highQualitySampling;
            c.focusDistance.value = focusDistance;
            c.aperture.value = aperture;
            c.focalLength.value = focalLength;
            c.bladeCount.value = bladeCount;
            c.bladeCurvature.value = bladeCurvature;
            c.bladeRotation.value = bladeRotation;
        }
    }
}
