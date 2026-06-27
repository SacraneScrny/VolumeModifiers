using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Rendering;

using VolumeModifiers.VolumeVariables;

namespace VolumeModifiers
{
    /// <summary>
    /// Drives every built-in URP post-processing override on the attached <see cref="Volume"/>
    /// through a <see cref="VolumeEffectChannel{TVar,TComponent}"/> per effect.
    /// </summary>
    /// <remarks>
    /// For each override present in the Volume's profile this exposes:
    /// <list type="bullet">
    /// <item>a public channel property (e.g. <see cref="WhiteBalance"/>) whose
    /// <c>Offset</c> is a regular additive <c>SimpleModifiable&lt;T&gt;</c> — use
    /// <c>controller.WhiteBalance.Offset.Add(() => myOffset)</c> for persistent,
    /// hand-managed modifiers;</item>
    /// <item>a <c>PushXxx(...)</c> method for one-shot temporary effects (e.g. a kick on every
    /// gunshot) that fades in/out and removes itself automatically — see <see cref="PushWhiteBalance"/>.</item>
    /// </list>
    /// Effects whose override isn't present in the profile have a <c>null</c> channel; every
    /// public API on this component no-ops safely when the channel is missing, so it's always
    /// safe to call <c>PushXxx</c> even if you're not sure the override was added to the profile.
    /// Add the relevant override to the Volume Profile in the inspector to enable each effect —
    /// this component does not add overrides to the profile for you.
    /// </remarks>
    [RequireComponent(typeof(Volume))]
    [AddComponentMenu("Rendering/Volume Effects Controller")]
    public sealed class VolumeEffectsController : MonoBehaviour
    {
        // NB: channel property names intentionally match the URP override class names
        // (WhiteBalance, Bloom, Vignette, ...) for a discoverable API. To avoid those names
        // shadowing the URP types themselves everywhere in this file, every reference to the
        // actual override type below is fully qualified
        // (UnityEngine.Rendering.Universal.WhiteBalance, etc).

        Volume _volume;

        public VolumeEffectChannel<WhiteBalanceVar, UnityEngine.Rendering.Universal.WhiteBalance> WhiteBalance { get; private set; }
        public VolumeEffectChannel<ColorAdjustmentsVar, UnityEngine.Rendering.Universal.ColorAdjustments> ColorAdjustments { get; private set; }
        public VolumeEffectChannel<BloomVar, UnityEngine.Rendering.Universal.Bloom> Bloom { get; private set; }
        public VolumeEffectChannel<VignetteVar, UnityEngine.Rendering.Universal.Vignette> Vignette { get; private set; }
        public VolumeEffectChannel<ChromaticAberrationVar, UnityEngine.Rendering.Universal.ChromaticAberration> ChromaticAberration { get; private set; }
        public VolumeEffectChannel<DepthOfFieldVar, UnityEngine.Rendering.Universal.DepthOfField> DepthOfField { get; private set; }
        public VolumeEffectChannel<LensDistortionVar, UnityEngine.Rendering.Universal.LensDistortion> LensDistortion { get; private set; }
        public VolumeEffectChannel<MotionBlurVar, UnityEngine.Rendering.Universal.MotionBlur> MotionBlur { get; private set; }
        public VolumeEffectChannel<PaniniProjectionVar, UnityEngine.Rendering.Universal.PaniniProjection> PaniniProjection { get; private set; }
        public VolumeEffectChannel<FilmGrainVar, UnityEngine.Rendering.Universal.FilmGrain> FilmGrain { get; private set; }
        public VolumeEffectChannel<ShadowsMidtonesHighlightsVar, UnityEngine.Rendering.Universal.ShadowsMidtonesHighlights> ShadowsMidtonesHighlights { get; private set; }
        public VolumeEffectChannel<SplitToningVar, UnityEngine.Rendering.Universal.SplitToning> SplitToning { get; private set; }
        public VolumeEffectChannel<ChannelMixerVar, UnityEngine.Rendering.Universal.ChannelMixer> ChannelMixer { get; private set; }
        public VolumeEffectChannel<LiftGammaGainVar, UnityEngine.Rendering.Universal.LiftGammaGain> LiftGammaGain { get; private set; }
        public VolumeEffectChannel<TonemappingVar, UnityEngine.Rendering.Universal.Tonemapping> Tonemapping { get; private set; }

        readonly List<Action<float>> _tickers = new();
        readonly List<Action> _appliers = new();

        void Awake()
        {
            _volume = GetComponent<Volume>();
            BuildChannels();
        }

        void BuildChannels()
        {
            var profile = _volume != null ? _volume.profile : null;
            if (profile == null)
            {
                Debug.LogWarning(
                    $"[VolumeEffectsController] '{name}' has no Volume Profile assigned; no effect channels were created.",
                    this);
                return;
            }

            WhiteBalance = TryBuild<WhiteBalanceVar, UnityEngine.Rendering.Universal.WhiteBalance>(profile, c => new WhiteBalanceVar(c));
            ColorAdjustments = TryBuild<ColorAdjustmentsVar, UnityEngine.Rendering.Universal.ColorAdjustments>(profile, c => new ColorAdjustmentsVar(c));
            Bloom = TryBuild<BloomVar, UnityEngine.Rendering.Universal.Bloom>(profile, c => new BloomVar(c));
            Vignette = TryBuild<VignetteVar, UnityEngine.Rendering.Universal.Vignette>(profile, c => new VignetteVar(c));
            ChromaticAberration = TryBuild<ChromaticAberrationVar, UnityEngine.Rendering.Universal.ChromaticAberration>(profile, c => new ChromaticAberrationVar(c));
            DepthOfField = TryBuild<DepthOfFieldVar, UnityEngine.Rendering.Universal.DepthOfField>(profile, c => new DepthOfFieldVar(c));
            LensDistortion = TryBuild<LensDistortionVar, UnityEngine.Rendering.Universal.LensDistortion>(profile, c => new LensDistortionVar(c));
            MotionBlur = TryBuild<MotionBlurVar, UnityEngine.Rendering.Universal.MotionBlur>(profile, c => new MotionBlurVar(c));
            PaniniProjection = TryBuild<PaniniProjectionVar, UnityEngine.Rendering.Universal.PaniniProjection>(profile, c => new PaniniProjectionVar(c));
            FilmGrain = TryBuild<FilmGrainVar, UnityEngine.Rendering.Universal.FilmGrain>(profile, c => new FilmGrainVar(c));
            ShadowsMidtonesHighlights = TryBuild<ShadowsMidtonesHighlightsVar, UnityEngine.Rendering.Universal.ShadowsMidtonesHighlights>(profile, c => new ShadowsMidtonesHighlightsVar(c));
            SplitToning = TryBuild<SplitToningVar, UnityEngine.Rendering.Universal.SplitToning>(profile, c => new SplitToningVar(c));
            ChannelMixer = TryBuild<ChannelMixerVar, UnityEngine.Rendering.Universal.ChannelMixer>(profile, c => new ChannelMixerVar(c));
            LiftGammaGain = TryBuild<LiftGammaGainVar, UnityEngine.Rendering.Universal.LiftGammaGain>(profile, c => new LiftGammaGainVar(c));
            Tonemapping = TryBuild<TonemappingVar, UnityEngine.Rendering.Universal.Tonemapping>(profile, c => new TonemappingVar(c));
        }

        VolumeEffectChannel<TVar, TComponent> TryBuild<TVar, TComponent>(
            VolumeProfile profile,
            Func<TComponent, TVar> snapshot)
            where TVar : struct, IVolumeVariable<TVar, TComponent>
            where TComponent : VolumeComponent
        {
            if (!profile.TryGet<TComponent>(out var component))
                return null;

            var channel = new VolumeEffectChannel<TVar, TComponent>(component, snapshot(component));
            _tickers.Add(channel.Tick);
            _appliers.Add(channel.Apply);
            return channel;
        }

        void Update()
        {
            var dt = Time.deltaTime;
            for (var i = 0; i < _tickers.Count; i++)
                _tickers[i](dt);
            for (var i = 0; i < _appliers.Count; i++)
                _appliers[i]();
        }

        // ----------------------------------------------------------------
        // PushXxx convenience API — fire a temporary offset from anywhere,
        // e.g. on every gunshot, without holding a reference to the channel.
        // ----------------------------------------------------------------

        /// <summary>
        /// Pushes a temporary White Balance offset (e.g. a warm kick on every muzzle flash).
        /// No-ops if the White Balance override isn't on this Volume's profile.
        /// </summary>
        public void PushWhiteBalance(WhiteBalanceVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => WhiteBalance?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Color Adjustments offset. No-ops if the override isn't present.</summary>
        public void PushColorAdjustments(ColorAdjustmentsVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => ColorAdjustments?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Bloom offset (e.g. a flash-bang style kick). No-ops if the override isn't present.</summary>
        public void PushBloom(BloomVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => Bloom?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Vignette offset (e.g. a hit-reaction darkening). No-ops if the override isn't present.</summary>
        public void PushVignette(VignetteVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => Vignette?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Chromatic Aberration offset (e.g. on every gunshot). No-ops if the override isn't present.</summary>
        public void PushChromaticAberration(ChromaticAberrationVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => ChromaticAberration?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Depth of Field offset. No-ops if the override isn't present.</summary>
        public void PushDepthOfField(DepthOfFieldVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => DepthOfField?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Lens Distortion offset (e.g. an explosion shockwave). No-ops if the override isn't present.</summary>
        public void PushLensDistortion(LensDistortionVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => LensDistortion?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Motion Blur offset. No-ops if the override isn't present.</summary>
        public void PushMotionBlur(MotionBlurVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => MotionBlur?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Panini Projection offset. No-ops if the override isn't present.</summary>
        public void PushPaniniProjection(PaniniProjectionVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => PaniniProjection?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Film Grain offset. No-ops if the override isn't present.</summary>
        public void PushFilmGrain(FilmGrainVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => FilmGrain?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Shadows/Midtones/Highlights offset. No-ops if the override isn't present.</summary>
        public void PushShadowsMidtonesHighlights(ShadowsMidtonesHighlightsVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => ShadowsMidtonesHighlights?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Split Toning offset. No-ops if the override isn't present.</summary>
        public void PushSplitToning(SplitToningVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => SplitToning?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Channel Mixer offset. No-ops if the override isn't present.</summary>
        public void PushChannelMixer(ChannelMixerVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => ChannelMixer?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Lift/Gamma/Gain offset. No-ops if the override isn't present.</summary>
        public void PushLiftGammaGain(LiftGammaGainVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => LiftGammaGain?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Tonemapping mode override (instant — Tonemapping has no numeric fields to fade). No-ops if the override isn't present.</summary>
        public void PushTonemapping(TonemappingVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => Tonemapping?.Push(offset, duration, fadeOutType, fadeInType);
    }
}
