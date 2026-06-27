using UnityEngine;
using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="ShadowsMidtonesHighlights"/> override.</summary>
    [System.Serializable]
    public struct ShadowsMidtonesHighlightsVar : IVolumeVariable<ShadowsMidtonesHighlightsVar, ShadowsMidtonesHighlights>
    {
        public Vector4 shadows;
        public Vector4 midtones;
        public Vector4 highlights;
        public float shadowsStart;
        public float shadowsEnd;
        public float highlightsStart;
        public float highlightsEnd;

        public ShadowsMidtonesHighlightsVar(ShadowsMidtonesHighlights c)
        {
            shadows = c.shadows.value;
            midtones = c.midtones.value;
            highlights = c.highlights.value;
            shadowsStart = c.shadowsStart.value;
            shadowsEnd = c.shadowsEnd.value;
            highlightsStart = c.highlightsStart.value;
            highlightsEnd = c.highlightsEnd.value;
        }

        public ShadowsMidtonesHighlightsVar Add(ShadowsMidtonesHighlightsVar v) => new()
        {
            shadows = shadows + v.shadows,
            midtones = midtones + v.midtones,
            highlights = highlights + v.highlights,
            shadowsStart = shadowsStart + v.shadowsStart,
            shadowsEnd = shadowsEnd + v.shadowsEnd,
            highlightsStart = highlightsStart + v.highlightsStart,
            highlightsEnd = highlightsEnd + v.highlightsEnd,
        };

        public ShadowsMidtonesHighlightsVar Multiply(ShadowsMidtonesHighlightsVar v) => new()
        {
            shadows = Vector4.Scale(shadows, v.shadows),
            midtones = Vector4.Scale(midtones, v.midtones),
            highlights = Vector4.Scale(highlights, v.highlights),
            shadowsStart = shadowsStart * v.shadowsStart,
            shadowsEnd = shadowsEnd * v.shadowsEnd,
            highlightsStart = highlightsStart * v.highlightsStart,
            highlightsEnd = highlightsEnd * v.highlightsEnd,
        };

        public ShadowsMidtonesHighlightsVar Scale(float t) => new()
        {
            shadows = shadows * t,
            midtones = midtones * t,
            highlights = highlights * t,
            shadowsStart = shadowsStart * t,
            shadowsEnd = shadowsEnd * t,
            highlightsStart = highlightsStart * t,
            highlightsEnd = highlightsEnd * t,
        };

        public void Apply(ShadowsMidtonesHighlights c)
        {
            c.shadows.value = shadows;
            c.midtones.value = midtones;
            c.highlights.value = highlights;
            c.shadowsStart.value = shadowsStart;
            c.shadowsEnd.value = shadowsEnd;
            c.highlightsStart.value = highlightsStart;
            c.highlightsEnd.value = highlightsEnd;
        }
    }
}
