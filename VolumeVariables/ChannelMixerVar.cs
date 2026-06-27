using UnityEngine.Rendering.Universal;

using VolumeModifiers;

namespace VolumeModifiers.VolumeVariables
{
    /// <summary>Additive/multiplicative snapshot of a <see cref="ChannelMixer"/> override.</summary>
    [System.Serializable]
    public struct ChannelMixerVar : IVolumeVariable<ChannelMixerVar, ChannelMixer>
    {
        public float redOutRedIn;
        public float redOutGreenIn;
        public float redOutBlueIn;
        public float greenOutRedIn;
        public float greenOutGreenIn;
        public float greenOutBlueIn;
        public float blueOutRedIn;
        public float blueOutGreenIn;
        public float blueOutBlueIn;

        public ChannelMixerVar(ChannelMixer c)
        {
            redOutRedIn = c.redOutRedIn.value;
            redOutGreenIn = c.redOutGreenIn.value;
            redOutBlueIn = c.redOutBlueIn.value;
            greenOutRedIn = c.greenOutRedIn.value;
            greenOutGreenIn = c.greenOutGreenIn.value;
            greenOutBlueIn = c.greenOutBlueIn.value;
            blueOutRedIn = c.blueOutRedIn.value;
            blueOutGreenIn = c.blueOutGreenIn.value;
            blueOutBlueIn = c.blueOutBlueIn.value;
        }

        public ChannelMixerVar Add(ChannelMixerVar v) => new()
        {
            redOutRedIn = redOutRedIn + v.redOutRedIn,
            redOutGreenIn = redOutGreenIn + v.redOutGreenIn,
            redOutBlueIn = redOutBlueIn + v.redOutBlueIn,
            greenOutRedIn = greenOutRedIn + v.greenOutRedIn,
            greenOutGreenIn = greenOutGreenIn + v.greenOutGreenIn,
            greenOutBlueIn = greenOutBlueIn + v.greenOutBlueIn,
            blueOutRedIn = blueOutRedIn + v.blueOutRedIn,
            blueOutGreenIn = blueOutGreenIn + v.blueOutGreenIn,
            blueOutBlueIn = blueOutBlueIn + v.blueOutBlueIn,
        };

        public ChannelMixerVar Multiply(ChannelMixerVar v) => new()
        {
            redOutRedIn = redOutRedIn * v.redOutRedIn,
            redOutGreenIn = redOutGreenIn * v.redOutGreenIn,
            redOutBlueIn = redOutBlueIn * v.redOutBlueIn,
            greenOutRedIn = greenOutRedIn * v.greenOutRedIn,
            greenOutGreenIn = greenOutGreenIn * v.greenOutGreenIn,
            greenOutBlueIn = greenOutBlueIn * v.greenOutBlueIn,
            blueOutRedIn = blueOutRedIn * v.blueOutRedIn,
            blueOutGreenIn = blueOutGreenIn * v.blueOutGreenIn,
            blueOutBlueIn = blueOutBlueIn * v.blueOutBlueIn,
        };

        public ChannelMixerVar Scale(float t) => new()
        {
            redOutRedIn = redOutRedIn * t,
            redOutGreenIn = redOutGreenIn * t,
            redOutBlueIn = redOutBlueIn * t,
            greenOutRedIn = greenOutRedIn * t,
            greenOutGreenIn = greenOutGreenIn * t,
            greenOutBlueIn = greenOutBlueIn * t,
            blueOutRedIn = blueOutRedIn * t,
            blueOutGreenIn = blueOutGreenIn * t,
            blueOutBlueIn = blueOutBlueIn * t,
        };

        public void Apply(ChannelMixer c)
        {
            c.redOutRedIn.value = redOutRedIn;
            c.redOutGreenIn.value = redOutGreenIn;
            c.redOutBlueIn.value = redOutBlueIn;
            c.greenOutRedIn.value = greenOutRedIn;
            c.greenOutGreenIn.value = greenOutGreenIn;
            c.greenOutBlueIn.value = greenOutBlueIn;
            c.blueOutRedIn.value = blueOutRedIn;
            c.blueOutGreenIn.value = blueOutGreenIn;
            c.blueOutBlueIn.value = blueOutBlueIn;
        }
    }
}
