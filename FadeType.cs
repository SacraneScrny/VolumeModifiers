namespace VolumeModifiers
{
    /// <summary>
    /// Shape of the transition curve used when a temporary Volume offset fades in or out.
    /// </summary>
    public enum FadeType
    {
        /// <summary>Applies/removes instantly, with no interpolation.</summary>
        None = 0,

        /// <summary>Constant-speed interpolation.</summary>
        Linear,

        /// <summary>Starts slow, speeds up toward the end.</summary>
        EaseIn,

        /// <summary>Starts fast, slows down toward the end.</summary>
        EaseOut,

        /// <summary>Slow at both ends, fast in the middle.</summary>
        EaseInOut,
    }
}
