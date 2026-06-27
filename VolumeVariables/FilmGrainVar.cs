using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>
    /// Additive/multiplicative snapshot of a <see cref="FilmGrain"/> override.
    /// <c>type</c> is an enum copied from the last-applied offset on <see cref="Apply"/>.
    /// </summary>
    [System.Serializable]
    public struct FilmGrainVar : IVolumeVariable<FilmGrainVar, FilmGrain>
    {
        public FilmGrainLookup type;
        public float intensity;
        public float response;

        public FilmGrainVar(FilmGrain c)
        {
            type = c.type.value;
            intensity = c.intensity.value;
            response = c.response.value;
        }

        public FilmGrainVar Add(FilmGrainVar v) => new()
        {
            type = v.type,
            intensity = intensity + v.intensity,
            response = response + v.response,
        };

        public FilmGrainVar Multiply(FilmGrainVar v) => new()
        {
            type = v.type,
            intensity = intensity * v.intensity,
            response = response * v.response,
        };

        public FilmGrainVar Scale(float t) => new()
        {
            type = type,
            intensity = intensity * t,
            response = response * t,
        };

        public void Apply(FilmGrain c)
        {
            c.type.value = type;
            c.intensity.value = intensity;
            c.response.value = response;
        }
    }
}
