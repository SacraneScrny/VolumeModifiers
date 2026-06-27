using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="SplitToning"/> override.</summary>
    [System.Serializable]
    public struct SplitToningVar : IVolumeVariable<SplitToningVar, SplitToning>
    {
        public Color shadows;
        public Color highlights;
        public float balance;

        public SplitToningVar(SplitToning c)
        {
            shadows = c.shadows.value;
            highlights = c.highlights.value;
            balance = c.balance.value;
        }

        public SplitToningVar Add(SplitToningVar v) => new()
        {
            shadows = shadows + v.shadows,
            highlights = highlights + v.highlights,
            balance = balance + v.balance,
        };

        public SplitToningVar Multiply(SplitToningVar v) => new()
        {
            shadows = shadows * v.shadows,
            highlights = highlights * v.highlights,
            balance = balance * v.balance,
        };

        public SplitToningVar Scale(float t) => new()
        {
            shadows = shadows * t,
            highlights = highlights * t,
            balance = balance * t,
        };

        public void Apply(SplitToning c)
        {
            c.shadows.value = shadows;
            c.highlights.value = highlights;
            c.balance.value = balance;
        }
    }
}
