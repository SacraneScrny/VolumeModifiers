using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="LiftGammaGain"/> override.</summary>
    [System.Serializable]
    public struct LiftGammaGainVar : IVolumeVariable<LiftGammaGainVar, LiftGammaGain>
    {
        public Vector4 lift;
        public Vector4 gamma;
        public Vector4 gain;

        public LiftGammaGainVar(LiftGammaGain c)
        {
            lift = c.lift.value;
            gamma = c.gamma.value;
            gain = c.gain.value;
        }

        public LiftGammaGainVar Add(LiftGammaGainVar v) => new()
        {
            lift = lift + v.lift,
            gamma = gamma + v.gamma,
            gain = gain + v.gain,
        };

        public LiftGammaGainVar Multiply(LiftGammaGainVar v) => new()
        {
            lift = Vector4.Scale(lift, v.lift),
            gamma = Vector4.Scale(gamma, v.gamma),
            gain = Vector4.Scale(gain, v.gain),
        };

        public LiftGammaGainVar Scale(float t) => new()
        {
            lift = lift * t,
            gamma = gamma * t,
            gain = gain * t,
        };

        public void Apply(LiftGammaGain c)
        {
            c.lift.value = lift;
            c.gamma.value = gamma;
            c.gain.value = gain;
        }
    }
}
