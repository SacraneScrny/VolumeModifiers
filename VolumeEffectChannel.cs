using System.Collections.Generic;

using ModifiableVariable;
using ModifiableVariable.Entities;
using ModifiableVariable.Stages.StageFactory;

using UnityEngine;
using UnityEngine.Rendering;

namespace VolumeModifiers
{
    /// <summary>
    /// Owns the modifiable value and the stack of active temporary ("push") effects for a single
    /// Volume override of type <typeparamref name="TComponent"/>, represented by <typeparamref name="TVar"/>.
    /// </summary>
    public sealed class VolumeEffectChannel<TVar, TComponent>
        where TVar : struct, IVolumeVariable<TVar, TComponent>
        where TComponent : VolumeComponent
    {
        /// <summary>The underlying additive + multiplicative value driving this effect.</summary>
        public Modifiable<TVar, General> Value { get; }

        /// <summary>The live Volume component this channel writes into.</summary>
        public TComponent Component { get; }

        readonly List<PushEntry> _pushes = new();

        internal VolumeEffectChannel(TComponent component, TVar baseValue)
        {
            Component = component;
            Value = new Modifiable<TVar, General>(baseValue);
        }

        /// <summary>Adds a persistent additive offset and returns a disposable handle to remove it later.</summary>
        public ModifierDelegateHandler<TVar> AddOffset(ModifierDelegate<TVar> modifier)
            => Value.Add(modifier, General.Flat);

        /// <summary>Adds a persistent multiplier and returns a disposable handle to remove it later.</summary>
        public ModifierDelegateHandler<TVar> AddMultiplier(ModifierDelegate<TVar> modifier)
            => Value.Add(modifier, General.Multiply);

        /// <summary>
        /// Adds a temporary additive offset on top of the current stack, fading in and out over
        /// time. Multiple concurrent pushes add together. Safe to call from anywhere — e.g. once
        /// per gunshot — without holding a reference afterwards; each push cleans itself up once finished.
        /// </summary>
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

            entry.Handler = AddOffset(entry.Evaluate);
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

        internal void Apply()
        {
            Value.Value.Apply(Component);
        }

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
