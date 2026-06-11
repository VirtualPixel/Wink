using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Wink
{
    // Wink: a one-eyed wink on its own key (default 4) that COMBINES with your current face. The winking
    // eye closes and reopens; the other eye keeps whatever expression you're holding. All six vanilla
    // expression keys stay untouched. Modded clients see the real wink (WinkNet RPC); unmodded clients
    // get a brief vanilla blink as the closest face their game can render. See PlayerExpressionPatch.
    [BepInPlugin("Vippy.Wink", "Wink", BuildInfo.Version)]
    public class WinkPlugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; private set; } = null!;

        private void Awake()
        {
            Log = Logger;
            gameObject.transform.parent = null;
            gameObject.hideFlags = HideFlags.HideAndDontSave;

            WinkConfig.Init(Config);
            new Harmony("Vippy.Wink").PatchAll();

            Logger.LogInfo($"Wink v{BuildInfo.Version} loaded");
        }
    }
}
