using ModifiableVariable.Stages.StageFactory;

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

using VolumeModifiers.VolumeVariables;

namespace VolumeModifiers
{
    /// <summary>
    /// Registers <see cref="StageArithmetic{T}"/> Add/Multiply operations for every
    /// <c>*Var</c> struct in <see cref="VolumeVariables"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="ModifiableVariable.Modifiable{T,TStage}"/> falls back to compiling <c>+</c>/<c>*</c>
    /// via Expression Trees for types that don't have one of those CLR operators defined, but our
    /// <c>*Var</c> structs are plain data (no operators), so that fallback would fail and silently
    /// drop the stage. Each struct already knows how to combine itself (its <c>Add</c>/<c>Multiply</c>
    /// methods), so this just forwards to those.
    /// </remarks>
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
