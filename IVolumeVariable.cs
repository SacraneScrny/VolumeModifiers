using UnityEngine.Rendering;

namespace VolumeModifiers
{
    /// <summary>
    /// A serializable snapshot of every public parameter of a Volume override
    /// (<typeparamref name="TComponent"/>), with additive/multiplicative combination and the
    /// ability to write itself back into a live component instance.
    /// </summary>
    /// <typeparam name="TSelf">The concrete struct implementing this interface (CRTP).</typeparam>
    /// <typeparam name="TComponent">The Volume component type this wraps (e.g. <c>WhiteBalance</c>).</typeparam>
    /// <remarks>
    /// Implementations are plain structs that mirror every public parameter of the wrapped
    /// component as a raw field (no <c>VolumeParameter</c> wrapper), so they are cheap to add,
    /// multiply and serialize. See any <c>*Var</c> struct in <c>VolumeVariables/</c> for the
    /// expected shape:
    /// <code>
    /// public struct WhiteBalanceVar : IVolumeVariable&lt;WhiteBalanceVar, WhiteBalance&gt;
    /// {
    ///     public float temperature;
    ///     public float tint;
    ///     // ctor from live component, Add, Multiply, Apply ...
    /// }
    /// </code>
    /// </remarks>
    public interface IVolumeVariable<TSelf, TComponent>
        where TSelf : struct, IVolumeVariable<TSelf, TComponent>
        where TComponent : VolumeComponent
    {
        /// <summary>Returns a new value with <paramref name="other"/>'s fields added to this one's, field by field.</summary>
        TSelf Add(TSelf other);

        /// <summary>Returns a new value with this one's fields multiplied by <paramref name="other"/>'s, field by field.</summary>
        TSelf Multiply(TSelf other);

        /// <summary>
        /// Returns a new value with every numeric field scaled by <paramref name="t"/> — used to
        /// fade an additive offset in/out smoothly. Non-numeric fields (enums, modes) are kept
        /// as-is, since fading a mode in/out doesn't make sense; they switch instantly instead.
        /// </summary>
        TSelf Scale(float t);

        /// <summary>Writes this value into the given live component instance.</summary>
        void Apply(TComponent component);
    }
}
