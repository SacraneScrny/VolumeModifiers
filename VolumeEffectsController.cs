using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Rendering;

using VolumeModifiers.VolumeVariables;

namespace VolumeModifiers
{
    /// <summary>
    /// Drives every built-in URP post-processing override on the attached <see cref="Volume"/>
    /// through a <see cref="VolumeEffectChannel{TVar,TComponent}"/> per effect. Effects whose
    /// override isn't present in the profile have a <c>null</c> channel; <c>PushXxx</c> methods
    /// no-op safely in that case, so it's always safe to call them.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    [AddComponentMenu("Rendering/Volume Effects Controller")]
    public sealed class VolumeEffectsController : MonoBehaviour
    {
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

        /// <summary>Pushes a temporary White Balance offset. No-ops if the override isn't present.</summary>
        public void PushWhiteBalance(WhiteBalanceVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => WhiteBalance?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Color Adjustments offset. No-ops if the override isn't present.</summary>
        public void PushColorAdjustments(ColorAdjustmentsVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => ColorAdjustments?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Bloom offset. No-ops if the override isn't present.</summary>
        public void PushBloom(BloomVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => Bloom?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Vignette offset. No-ops if the override isn't present.</summary>
        public void PushVignette(VignetteVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => Vignette?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Chromatic Aberration offset. No-ops if the override isn't present.</summary>
        public void PushChromaticAberration(ChromaticAberrationVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => ChromaticAberration?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Depth of Field offset. No-ops if the override isn't present.</summary>
        public void PushDepthOfField(DepthOfFieldVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => DepthOfField?.Push(offset, duration, fadeOutType, fadeInType);

        /// <summary>Pushes a temporary Lens Distortion offset. No-ops if the override isn't present.</summary>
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

        /// <summary>Pushes a temporary Tonemapping mode override. No-ops if the override isn't present.</summary>
        public void PushTonemapping(TonemappingVar offset, float duration, FadeType fadeOutType = FadeType.None, FadeType fadeInType = FadeType.None)
            => Tonemapping?.Push(offset, duration, fadeOutType, fadeInType);
    }
}
