using ModifiableVariable.Stages.StageFactory;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

using VolumeModifiers.VolumeVariables;

namespace VolumeModifiers
{
    /// <summary>Registers Add/Multiply arithmetic for every <c>*Var</c> struct so <see cref="VolumeEffectChannel{TVar,TComponent}"/> can use them in a <c>Modifiable</c> stage.</summary>
    public static class VolumeArithmeticBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Init()
        {
            Register<WhiteBalanceVar, WhiteBalance>();
            Register<ColorAdjustmentsVar, ColorAdjustments>();
            Register<BloomVar, Bloom>();
            Register<VignetteVar, Vignette>();
            Register<ChromaticAberrationVar, ChromaticAberration>();
            Register<DepthOfFieldVar, DepthOfField>();
            Register<LensDistortionVar, LensDistortion>();
            Register<MotionBlurVar, MotionBlur>();
            Register<PaniniProjectionVar, PaniniProjection>();
            Register<FilmGrainVar, FilmGrain>();
            Register<ShadowsMidtonesHighlightsVar, ShadowsMidtonesHighlights>();
            Register<SplitToningVar, SplitToning>();
            Register<ChannelMixerVar, ChannelMixer>();
            Register<LiftGammaGainVar, LiftGammaGain>();
            Register<TonemappingVar, Tonemapping>();
        }

        static void Register<TVar, TComponent>()
            where TVar : struct, IVolumeVariable<TVar, TComponent>
            where TComponent : VolumeComponent
        {
            StageArithmetic<TVar>.Register(StageOpKind.Add, (a, b) => a.Add(b));
            StageArithmetic<TVar>.Register(StageOpKind.Multiply, (a, b) => a.Multiply(b));
        }
    }
}
