using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="ChromaticAberration"/> override.</summary>
    [System.Serializable]
    public struct ChromaticAberrationVar : IVolumeVariable<ChromaticAberrationVar, ChromaticAberration>
    {
        public float intensity;

        public ChromaticAberrationVar(ChromaticAberration c)
        {
            intensity = c.intensity.value;
        }

        public ChromaticAberrationVar Add(ChromaticAberrationVar v) => new()
        {
            intensity = intensity + v.intensity,
        };

        public ChromaticAberrationVar Multiply(ChromaticAberrationVar v) => new()
        {
            intensity = intensity * v.intensity,
        };

        public ChromaticAberrationVar Scale(float t) => new()
        {
            intensity = intensity * t,
        };

        public void Apply(ChromaticAberration c)
        {
            c.intensity.value = intensity;
        }
    }
}
