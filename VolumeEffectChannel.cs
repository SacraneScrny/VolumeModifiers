using System.Collections.Generic;

using ModifiableVariable;
using ModifiableVariable.Entities;

using UnityEngine;
using UnityEngine.Rendering;

namespace VolumeModifiers
{
    /// <summary>
    /// Owns the modifiable offset and the stack of active temporary ("push") effects for a single
    /// Volume override of type <typeparamref name="TComponent"/>, represented by
    /// <typeparamref name="TVar"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="Offset"/> is a regular <see cref="SimpleModifiable{T}"/> — use its own
    /// <c>Add</c>/<c>Remove</c> API directly for persistent, hand-managed modifiers (buffs,
    /// settings, etc). <see cref="Push"/> is the convenience API for fire-and-forget temporary
    /// effects (e.g. a kick on every gunshot): it adds its own modifier into the same additive
    /// stage, so persistent offsets and temporary pushes add together automatically, and it
    /// removes itself once it has fully faded out. Call <see cref="Tick"/> once per frame (the
    /// owning controller's <c>Update</c> does this for every channel) to advance and clean up pushes.
    /// </remarks>
    public sealed class VolumeEffectChannel<TVar, TComponent>
        where TVar : struct, IVolumeVariable<TVar, TComponent>
        where TComponent : VolumeComponent
    {
        /// <summary>Persistent additive offset stack. Add/remove modifiers directly for hand-managed effects.</summary>
        public SimpleModifiable<TVar> Offset { get; }

        readonly List<PushEntry> _pushes = new();
        readonly TComponent _component;

        internal VolumeEffectChannel(TComponent component, TVar baseValue)
        {
            _component = component;
            Offset = new SimpleModifiable<TVar>(baseValue);
        }

        /// <summary>The live Volume component this channel writes into.</summary>
        public TComponent Component => _component;

        /// <summary>
        /// Adds a temporary offset on top of the current stack, fading in and out over time.
        /// Multiple concurrent pushes add together (and with anything already in <see cref="Offset"/>).
        /// Safe to call from anywhere — e.g. once per gunshot — without holding a reference to
        /// this channel afterwards; each push cleans itself up once finished.
        /// </summary>
        /// <param name="offset">The offset to add, at full strength.</param>
        /// <param name="duration">How long the push stays at full strength, in seconds (not counting fade in/out).</param>
        /// <param name="fadeOutType">Shape of the fade-out curve as the push ends. Default is an instant cut.</param>
        /// <param name="fadeInType">Shape of the fade-in curve as the push starts. Default (<see cref="FadeType.None"/>) applies instantly.</param>
        /// <param name="fadeInDuration">Fade-in length in seconds. Ignored when <paramref name="fadeInType"/> is <see cref="FadeType.None"/>.</param>
        /// <param name="fadeOutDuration">Fade-out length in seconds. Ignored when <paramref name="fadeOutType"/> is <see cref="FadeType.None"/>.</param>
        /// <returns>A handle that can be used with <see cref="CancelPush"/> to cut the push short.</returns>
        public ModifierDelegateHandler<TVar> Push(
            TVar offset,
            float duration,
            FadeType fadeOutType = FadeType.None,
            FadeType fadeInType = FadeType.None,
            float fadeInDuration = 0.15f,
            float fadeOutDuration = 0.25f)
        {
            var entry = new PushEntry(
                offset,
                fadeInType,
                fadeOutType,
                fadeInType == FadeType.None ? 0f : Mathf.Max(0f, fadeInDuration),
                fadeOutType == FadeType.None ? 0f : Mathf.Max(0f, fadeOutDuration),
                Mathf.Max(0f, duration));

            entry.Handler = Offset.Add(entry.Evaluate);
            _pushes.Add(entry);
            return entry.Handler;
        }

        /// <summary>Immediately removes a push started by <see cref="Push"/>, skipping any fade-out.</summary>
        public void CancelPush(ModifierDelegateHandler<TVar> handler)
        {
            for (var i = _pushes.Count - 1; i >= 0; i--)
            {
                if (!Equals(_pushes[i].Handler.Modifier, handler.Modifier))
                    continue;

                _pushes[i].Handler.Dispose();
                _pushes.RemoveAt(i);
                return;
            }
        }

        /// <summary>Removes every active push immediately, skipping fade-out.</summary>
        public void ClearPushes()
        {
            for (var i = 0; i < _pushes.Count; i++)
                _pushes[i].Handler.Dispose();
            _pushes.Clear();
        }

        /// <summary>Advances all active pushes by <paramref name="deltaTime"/> and removes finished ones.</summary>
        internal void Tick(float deltaTime)
        {
            for (var i = _pushes.Count - 1; i >= 0; i--)
            {
                var entry = _pushes[i];
                entry.Elapsed += deltaTime;

                if (entry.IsFinished)
                {
                    entry.Handler.Dispose();
                    _pushes.RemoveAt(i);
                }
            }
        }

        /// <summary>Writes the current computed offset into the live component.</summary>
        internal void Apply()
        {
            Offset.Value.Apply(_component);
        }

        /// <summary>True while there is at least one hand-added modifier or active push.</summary>
        public bool HasActiveModifiers => Offset.Count > 0;

        /// <summary>One active temporary push: its shape plus how far along it currently is.</summary>
        sealed class PushEntry
        {
            readonly TVar _offset;
            readonly FadeType _fadeInType;
            readonly FadeType _fadeOutType;
            readonly float _fadeInDuration;
            readonly float _fadeOutDuration;
            readonly float _holdDuration;

            public float Elapsed;
            public ModifierDelegateHandler<TVar> Handler;

            public PushEntry(
                TVar offset,
                FadeType fadeInType,
                FadeType fadeOutType,
                float fadeInDuration,
                float fadeOutDuration,
                float holdDuration)
            {
                _offset = offset;
                _fadeInType = fadeInType;
                _fadeOutType = fadeOutType;
                _fadeInDuration = fadeInDuration;
                _fadeOutDuration = fadeOutDuration;
                _holdDuration = holdDuration;
            }

            public bool IsFinished => Elapsed >= _fadeInDuration + _holdDuration + _fadeOutDuration;

            /// <summary>The modifier delegate registered on the owning channel's <c>Offset</c>.</summary>
            public TVar Evaluate()
            {
                var t = ComputeFactor();
                return t >= 1f ? _offset : _offset.Scale(t);
            }

            float ComputeFactor()
            {
                if (Elapsed < _fadeInDuration)
                {
                    var t = _fadeInDuration <= 0f ? 1f : Elapsed / _fadeInDuration;
                    return Fade.Evaluate(_fadeInType, t);
                }

                var afterHold = Elapsed - _fadeInDuration - _holdDuration;
                if (afterHold <= 0f)
                    return 1f;

                if (_fadeOutDuration <= 0f)
                    return 0f;

                var t2 = Mathf.Clamp01(afterHold / _fadeOutDuration);
                return 1f - Fade.Evaluate(_fadeOutType, t2);
            }
        }
    }
}
