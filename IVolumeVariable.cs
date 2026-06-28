using UnityEngine.Rendering;

namespace VolumeModifiers
{
    /// <summary>
    /// A snapshot of every parameter of a Volume override (<typeparamref name="TComponent"/>),
    /// with additive/multiplicative combination and the ability to write itself back into a
    /// live component instance.
    /// </summary>
    public interface IVolumeVariable<TSelf, TComponent>
        where TSelf : struct, IVolumeVariable<TSelf, TComponent>
        where TComponent : VolumeComponent
    {
        /// <summary>Returns a new value with <paramref name="other"/>'s fields added to this one's, field by field.</summary>
        TSelf Add(TSelf other);

        /// <summary>Returns a new value with this one's fields multiplied by <paramref name="other"/>'s, field by field.</summary>
        TSelf Multiply(TSelf other);

        /// <summary>Returns a new value with every numeric field scaled by <paramref name="t"/>.</summary>
        TSelf Scale(float t);

        /// <summary>Writes this value into the given live component instance.</summary>
        void Apply(TComponent component);
    }
}
