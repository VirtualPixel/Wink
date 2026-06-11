using BepInEx.Configuration;
using UnityEngine;

namespace Wink
{
    internal static class WinkConfig
    {
        // The vanilla closed-eyes face - used as the learned "shut" pose and as the
        // blink fallback we flash to players without the mod.
        public const int BlinkSlot = 4;

        // Style values for the dropdown. Strings instead of an enum so the
        // in-game config renders spaced, human labels.
        public const string StyleNormal = "Normal";
        public const string StyleSeductive = "Seductive";

        public static ConfigEntry<KeyCode> WinkKey = null!;
        public static ConfigEntry<string> Style = null!;
        public static ConfigEntry<bool> BlinkForOthers = null!;
        public static ConfigEntry<bool> WinkLeftEye = null!;
        public static ConfigEntry<float> NormalDuration = null!;
        public static ConfigEntry<float> SeductiveDuration = null!;
        public static ConfigEntry<float> EyelidSpeed = null!;
        public static ConfigEntry<float> SultryLid = null!;
        public static ConfigEntry<float> HeadTilt = null!;

        public static void Init(ConfigFile config)
        {
            WinkKey = config.Bind("Wink", "Wink key", KeyCode.Alpha4,
                "Wink. Pick which wink it does with the 'Wink style' setting. The inventory keys (1-3) and the " +
                "six expression keys (5-0) stay vanilla.");

            Style = config.Bind("Wink", "Wink style", StyleNormal, new ConfigDescription(
                "Normal is a quick close-and-reopen. Seductive is slower - the other eye goes half-lidded and the head tilts.",
                new AcceptableValueList<string>(StyleNormal, StyleSeductive)));

            BlinkForOthers = config.Bind("Wink", "Blink for unmodded players", true,
                "Also flash the vanilla closed-eyes face for a split second so players WITHOUT the mod see a quick " +
                "blink instead of nothing. Players with the mod always see the real one-eyed wink.");

            WinkLeftEye = config.Bind("Wink", "Wink the left eye", false,
                "Close the LEFT eye instead of the right.");

            NormalDuration = config.Bind("Wink", "Normal wink duration", 0.35f, new ConfigDescription(
                "Seconds for the normal wink's close-and-reopen.",
                new AcceptableValueRange<float>(0.15f, 1f)));

            SeductiveDuration = config.Bind("Wink", "Seductive wink duration", 0.7f, new ConfigDescription(
                "Seconds for the seductive wink's close-and-reopen. Higher = slower, more deliberate.",
                new AcceptableValueRange<float>(0.2f, 2f)));

            EyelidSpeed = config.Bind("Wink", "Eyelid speed", 18f, new ConfigDescription(
                "Eyelid spring smoothing (vanilla 20). Lower is softer.",
                new AcceptableValueRange<float>(8f, 60f)));

            SultryLid = config.Bind("Wink", "Sultry lid", 0.4f, new ConfigDescription(
                "Seductive wink only: how far the OTHER eye half-closes (bedroom eyes). 0 = wide open.",
                new AcceptableValueRange<float>(0f, 0.85f)));

            HeadTilt = config.Bind("Wink", "Head tilt", 10f, new ConfigDescription(
                "Seductive wink only: head tilt in degrees (sign flips direction). 0 = none.",
                new AcceptableValueRange<float>(-25f, 25f)));
        }
    }
}
