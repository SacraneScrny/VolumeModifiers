using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>
    /// Snapshot of a <see cref="Tonemapping"/> override. Tonemapping exposes only a mode enum,
    /// so there's nothing to numerically blend — <see cref="Add"/> and <see cref="Multiply"/>
    /// both just take the right-hand mode, matching the override-only semantics of this effect.
    /// </summary>
    [System.Serializable]
    public struct TonemappingVar : IVolumeVariable<TonemappingVar, Tonemapping>
    {
        public TonemappingMode mode;

        public TonemappingVar(Tonemapping c)
        {
            mode = c.mode.value;
        }

        public TonemappingVar Add(TonemappingVar v) => new() { mode = v.mode };

        public TonemappingVar Multiply(TonemappingVar v) => new() { mode = v.mode };

        public TonemappingVar Scale(float t) => new() { mode = mode };

        public void Apply(Tonemapping c)
        {
            c.mode.value = mode;
        }
    }
}
