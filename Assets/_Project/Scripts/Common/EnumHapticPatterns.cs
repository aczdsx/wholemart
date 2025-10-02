#define USE_HAPTIC
#if USE_HAPTIC
using Lofelt.NiceVibrations;
#endif

namespace WholeMart.Common
{
    public struct HapticConstant
    {
        public float Amplitude;
        public float Frequency;
        public float Duration;
    }
    public struct HapticEmphasis
    {
        public float Amplitude;
        public float Frequency;
    }

    public static class HapticPatternsHelper
    {
        public static void PlayHaptic(HapticConstant haptic)
        {
#if USE_HAPTIC
            HapticPatterns.PlayConstant(haptic.Amplitude, haptic.Frequency, haptic.Duration);
#endif
        }

        public static void PlayHaptic(HapticEmphasis haptic)
        {
#if USE_HAPTIC
            HapticPatterns.PlayEmphasis(haptic.Amplitude, haptic.Frequency);
#endif
        }

        private static HapticConstant soft = new HapticConstant
        {
            Amplitude = 0.4f,
            Frequency = 1f,
            Duration = 0.005f
        };
        public static void PlaySoftHaptic()
        {
            if (!SettingOptions.IsVibrate)
                return;

            PlayHaptic(soft);
        }

        private static HapticConstant hard = new HapticConstant
        {
            Amplitude = 0.6f,
            Frequency = 1f,
            Duration = 0.005f
        };
        public static void PlayHardHaptic()
        {
            if (!SettingOptions.IsVibrate)
                return;

            PlayHaptic(hard);
        }
    }
}
