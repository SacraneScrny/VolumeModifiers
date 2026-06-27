using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="PaniniProjection"/> override.</summary>
    [System.Serializable]
    public struct PaniniProjectionVar : IVolumeVariable<PaniniProjectionVar, PaniniProjection>
    {
        public float distance;
        public float cropToFit;

        public PaniniProjectionVar(PaniniProjection c)
        {
            distance = c.distance.value;
            cropToFit = c.cropToFit.value;
        }

        public PaniniProjectionVar Add(PaniniProjectionVar v) => new()
        {
            distance = distance + v.distance,
            cropToFit = cropToFit + v.cropToFit,
        };

        public PaniniProjectionVar Multiply(PaniniProjectionVar v) => new()
        {
            distance = distance * v.distance,
            cropToFit = cropToFit * v.cropToFit,
        };

        public PaniniProjectionVar Scale(float t) => new()
        {
            distance = distance * t,
            cropToFit = cropToFit * t,
        };

        public void Apply(PaniniProjection c)
        {
            c.distance.value = distance;
            c.cropToFit.value = cropToFit;
        }
    }
}
