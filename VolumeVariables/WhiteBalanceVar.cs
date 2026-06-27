using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="WhiteBalance"/> override.</summary>
    [System.Serializable]
    public struct WhiteBalanceVar : IVolumeVariable<WhiteBalanceVar, WhiteBalance>
    {
        public float temperature;
        public float tint;

        public WhiteBalanceVar(WhiteBalance c)
        {
            temperature = c.temperature.value;
            tint = c.tint.value;
        }

        public WhiteBalanceVar Add(WhiteBalanceVar v) => new()
        {
            temperature = temperature + v.temperature,
            tint = tint + v.tint,
        };

        public WhiteBalanceVar Multiply(WhiteBalanceVar v) => new()
        {
            temperature = temperature * v.temperature,
            tint = tint * v.tint,
        };

        public WhiteBalanceVar Scale(float t) => new()
        {
            temperature = temperature * t,
            tint = tint * t,
        };

        public void Apply(WhiteBalance c)
        {
            c.temperature.value = temperature;
            c.tint.value = tint;
        }
    }
}
