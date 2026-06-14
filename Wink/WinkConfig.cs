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
        public static ConfigEntry<float> PreviewLeadIn = null!;
        public static ConfigEntry<float> PreviewHold = null!;

        public static void Init(ConfigFile config)
        {
            WinkKey = config.Bind("Wink", "Wink key", KeyCode.Alpha4,
                "Key that plays the wink. This is a NEW expression on its own key, nothing the game ships with is " +
                "changed: the inventory keys (1-3) and the six vanilla expression keys (5-0) stay exactly as they are. " +
                "Default is Alpha4, which is Unity's name for the 4 key on the number row (not the numpad). " +
                "Pick which wink it plays with the 'Wink style' setting.");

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

            PreviewLeadIn = config.Bind("Wink", "Preview lead-in", 0.5f, new ConfigDescription(
                "Seconds the bottom preview holds your face open AFTER it has fully risen, before the wink " +
                "plays. The wink already waits for the preview to finish rising; this is the extra beat on " +
                "top of that. Preview only - the wink others see in-world stays instant.",
                new AcceptableValueRange<float>(0f, 3f)));

            PreviewHold = config.Bind("Wink", "Preview hold", 0.9f, new ConfigDescription(
                "Seconds the bottom preview lingers after the wink finishes, before it settles back. " +
                "Preview only - your in-world wink is unaffected.",
                new AcceptableValueRange<float>(0f, 3f)));
        }
    }
}
