using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Wink
{
    // The "closed eyelid" pose, learned at runtime from the game's own most-closed expression - so we
    // never hardcode angles and it matches whatever the prefab uses.
    internal static class WinkState
    {
        internal static EyeSettings? Closed;

        internal static void EnsureClosed(List<ExpressionSettings> expressions)
        {
            if (Closed != null || expressions == null) return;
            float best = float.NegativeInfinity;
            EyeSettings? bestEye = null;
            foreach (var e in expressions)
            {
                if (e == null) continue;
                foreach (var eye in new[] { e.leftEye, e.rightEye })
                    if (eye != null && eye.upperLidClosedPercent > best) { best = eye.upperLidClosedPercent; bestEye = eye; }
            }
            if (bestEye != null) Closed = Copy(bestEye);
        }

        private static EyeSettings Copy(EyeSettings s) => new EyeSettings
        {
            upperLidAngle = s.upperLidAngle,
            upperLidClosedPercent = s.upperLidClosedPercent,
            upperLidClosedPercentJitterAmount = s.upperLidClosedPercentJitterAmount,
            upperLidClosedPercentJitterSpeed = s.upperLidClosedPercentJitterSpeed,
            lowerLidAngle = s.lowerLidAngle,
            lowerLidClosedPercent = s.lowerLidClosedPercent,
            lowerLidClosedPercentJitterAmount = s.lowerLidClosedPercentJitterAmount,
            lowerLidClosedPercentJitterSpeed = s.lowerLidClosedPercentJitterSpeed,
            pupilSize = s.pupilSize,
            pupilSizeJitterAmount = s.pupilSizeJitterAmount,
            pupilSizeJitterSpeed = s.pupilSizeJitterSpeed,
            pupilPositionJitter = s.pupilPositionJitter,
            pupilPositionJitterAmount = s.pupilPositionJitterAmount,
            pupilOffsetRotationX = s.pupilOffsetRotationX,
            pupilOffsetRotationY = s.pupilOffsetRotationY,
        };
    }

    internal enum WinkStyle { Normal = 0, Seductive = 1 }

    // Per-face one-shot wink: close -> reopen across the style's duration, drawn by WinkBlendPatch.
    // Keyed per PlayerExpression so the in-world Semibot and the bottom preview animate independently.
    // Entries live only while a wink plays - Tick removes them when done, and Start sweeps keys whose
    // PlayerExpression was destroyed mid-wink (scene change), so the dict never grows.
    internal static class WinkAnim
    {
        private class Anim { public bool WaitUp; public float LeadIn; public float Timer; public float Dur; public float Hold; public WinkStyle Style; public float Amount; }

        // The preview doll sits at 0.7 scale while idle and lerps to 1.0 when summoned. Treat it as
        // "fully up" once it has essentially reached full size, so the wink never starts mid-rise.
        private const float PreviewUpThreshold = 0.95f;

        private static readonly Dictionary<PlayerExpression, Anim> _anims = new();
        private static readonly List<PlayerExpression> _dead = new();

        // leadIn/hold pad the wink with a beat of held-open face before and after. The in-world avatar
        // passes 0/0/false (instant, responsive, matches the networked send); the bottom preview passes
        // the configured pad and waitForPreviewUp=true so its wink waits for the doll to finish rising,
        // then holds a beat, winks, and lingers before it settles back.
        public static void Start(PlayerExpression pe, WinkStyle style, float leadIn = 0f, float hold = 0f, bool waitForPreviewUp = false)
        {
            // Unity fake-null: the reference is alive (hashable), the underlying object is destroyed.
            foreach (var key in _anims.Keys)
                if (key == null) _dead.Add(key!);
            foreach (var key in _dead) _anims.Remove(key);
            _dead.Clear();

            float dur = Mathf.Max(0.05f, style == WinkStyle.Seductive
                ? WinkConfig.SeductiveDuration.Value
                : WinkConfig.NormalDuration.Value);
            _anims[pe] = new Anim
            {
                WaitUp = waitForPreviewUp,
                LeadIn = Mathf.Max(0f, leadIn),
                Timer = dur,
                Dur = dur,
                Hold = Mathf.Max(0f, hold),
                Style = style,
            };
        }

        public static void Tick(PlayerExpression pe)
        {
            if (!_anims.TryGetValue(pe, out var a)) return;

            // Preview only: hold the wink (eyes open) until the doll has finished rising to full size,
            // so it never starts winking mid-pop-up. The in-world avatar never sets this, so the wink
            // others see stays instant.
            if (a.WaitUp)
            {
                var ui = PlayerExpressionsUI.instance;
                if (ui != null && ui.rectShrink != null && ui.rectShrink.localScale.x < PreviewUpThreshold)
                {
                    a.Amount = 0f;
                    return;
                }
                a.WaitUp = false;
            }

            // Lead-in: a slight beat of held-open face once the preview is up, before the wink starts.
            if (a.LeadIn > 0f) { a.LeadIn -= Time.deltaTime; a.Amount = 0f; return; }

            // The wink: 0 (open) -> 1 (shut) -> 0 (open) across the duration.
            if (a.Timer > 0f)
            {
                a.Timer -= Time.deltaTime;
                if (a.Timer > 0f) { a.Amount = Mathf.Sin(Mathf.PI * (1f - a.Timer / a.Dur)); return; }
                a.Amount = 0f;
            }

            // Hold: keep the face open for a beat after the wink before letting it expire.
            if (a.Hold > 0f) { a.Hold -= Time.deltaTime; a.Amount = 0f; return; }

            _anims.Remove(pe);
        }

        public static bool TryGet(PlayerExpression pe, out float amount, out WinkStyle style)
        {
            if (_anims.TryGetValue(pe, out var a)) { amount = a.Amount; style = a.Style; return true; }
            amount = 0f;
            style = WinkStyle.Normal;
            return false;
        }
    }

    // On setup: learn the closed pose and soften the eyelid springs. No slot is repurposed -
    // all six expression keys stay fully vanilla; the wink is an overlay on its own key.
    [HarmonyPatch(typeof(PlayerExpression), "Start")]
    internal static class WinkSetupPatch
    {
        private static bool _logged;

        [HarmonyPostfix]
        public static void Postfix(PlayerExpression __instance)
        {
            var expressions = __instance.expressions;
            if (expressions == null) return;

            WinkState.EnsureClosed(expressions);

            if (!_logged)
            {
                _logged = true;
                WinkPlugin.Log.LogInfo($"[Wink] {expressions.Count} expressions, wink on {WinkConfig.WinkKey.Value}");
            }

            float spd = WinkConfig.EyelidSpeed.Value;
            SetSpeed(__instance.leftUpperLidClosedAngle, spd);
            SetSpeed(__instance.leftLowerLidClosedAngle, spd);
            SetSpeed(__instance.rightUpperLidClosedAngle, spd);
            SetSpeed(__instance.rightLowerLidClosedAngle, spd);
        }

        private static void SetSpeed(SpringFloat? spring, float spd) { if (spring != null) spring.speed = spd; }
    }

    // Per frame: read the wink key, advance the animation, and keep the expression machinery awake
    // while a wink plays. At rest the eyelid objects are disabled and BlendEyeSettings never runs, so
    // a wink-from-rest must put time on slot 0's timer (flips isExpressing -> eyelids activate) and
    // hold neutral's weight up so the blend has a base face to wink from.
    [HarmonyPatch(typeof(PlayerExpression), "Update")]
    internal static class WinkUpdatePatch
    {
        // Expression weights run 0-100; anything under this is decay residue, not a held face.
        private const float HeldFaceMinWeight = 5f;
        // Keeps isExpressing alive between our postfixes - longer than one frame, shorter than
        // the 0.2s vanilla gives a tapped expression.
        private const float KeepAliveTimer = 0.1f;

        [HarmonyPostfix]
        public static void Postfix(PlayerExpression __instance)
        {
            var expressions = __instance.expressions;
            if (expressions == null || expressions.Count == 0) return;

            // Read the key on the in-world avatar only. The bottom preview can't read it itself:
            // its GameObject is deactivated while idle (PlayerExpressionsUI hides the doll), and a
            // one-frame keydown is gone by the time it wakes - vanilla gets away with this because
            // expressions are hold-keys. So we start the preview's wink for it, explicitly.
            var vis = __instance.playerVisuals;
            // The local Semibot driving the in-world face and the wink key - not a menu/preview avatar.
            bool isWorldAvatar = __instance.isLocal && vis != null && !vis.isMenuAvatar
                && __instance.playerAvatar != null
                && __instance == __instance.playerAvatar.playerExpression;

            if (isWorldAvatar && MenuManager.instance != null && !MenuManager.instance.currentMenuPage)
            {
                if (Input.GetKeyDown(WinkConfig.WinkKey.Value))
                {
                    var pressedStyle = WinkConfig.Style.Value == WinkConfig.StyleSeductive
                        ? WinkStyle.Seductive : WinkStyle.Normal;
                    WinkAnim.Start(__instance, pressedStyle);

                    var ui = PlayerExpressionsUI.instance;
                    if (ui != null)
                    {
                        // Same as vanilla key presses: full-size preview while it plays - and arm the
                        // doll's own wink so it's already running when the doll activates. Pad the doll's
                        // wink with a lead-in/hold so it settles fully before winking and lingers after,
                        // instead of firing mid-pop-up.
                        ui.ShrinkReset();
                        if (ui.playerExpression != null)
                            WinkAnim.Start(ui.playerExpression, pressedStyle,
                                WinkConfig.PreviewLeadIn.Value, WinkConfig.PreviewHold.Value,
                                waitForPreviewUp: true);
                    }

                    if (!__instance.onlyVisualRepresentation)
                        WinkNet.Send(__instance.playerAvatar!, pressedStyle); // isWorldAvatar proved non-null
                }
            }

            WinkAnim.Tick(__instance);
            bool ownAnim = WinkAnim.TryGet(__instance, out float amt, out WinkStyle style);

            // The preview doll is only shown while the LOCAL in-world avatar reads as expressing, but it
            // rides its own (longer) padded wink: wait-for-rise, beat, wink, then a hold. The in-world
            // wink is instant, so without help the avatar stops expressing ~one wink later and the game
            // dismisses the doll before its wink has even reopened. So the always-running world avatar
            // nurses the doll: it keeps itself expressing and re-pins the doll at full size for as long
            // as the doll's wink is alive. (The world avatar's own wink to others stays instant.)
            bool nurseDoll = false;
            var pui = PlayerExpressionsUI.instance;
            if (pui != null && pui.playerExpression != null
                && WinkAnim.TryGet(pui.playerExpression, out _, out _))
            {
                // The doll and the world avatar are distinct PlayerExpression instances, so at most one
                // branch matches __instance per tick. Either way, re-pin the doll at full size.
                if (pui.playerExpression == __instance || isWorldAvatar) pui.ShrinkReset();
                nurseDoll = isWorldAvatar;
            }

            if (!ownAnim && !nurseDoll) return;

            // Keep isExpressing true so the eyelids stay rigged (own wink) and the doll stays shown
            // (nursing). Wink-from-rest: no real expression is up, so give the blend the neutral face as a
            // base. (Excludes the blink slot - on receiving clients its weight is the incoming blink, not a
            // face the sender is holding.)
            expressions[0].timer = Mathf.Max(expressions[0].timer, KeepAliveTimer);
            float held = 0f;
            for (int i = 1; i < expressions.Count; i++)
                if (i != WinkConfig.BlinkSlot) held += expressions[i].weight;
            if (held < HeldFaceMinWeight) expressions[0].weight = 100f;

            // Head tilt only while THIS instance's own wink is actually playing.
            if (ownAnim && vis != null && style == WinkStyle.Seductive)
                vis.HeadTiltOverride(WinkConfig.HeadTilt.Value * amt);
        }
    }

    // Draw the wink on top of whatever the blend produced: the winking eye travels current -> shut ->
    // current once; the other eye keeps its expression, just a little lidded. If the vanilla blink we
    // broadcast for unmodded players is mixed in (it closes BOTH eyes), subtract it out exactly first -
    // the blend is a plain weighted average, and we know the blink slot's data and weight.
    [HarmonyPatch(typeof(PlayerExpression), "BlendEyeSettings")]
    internal static class WinkBlendPatch
    {
        [HarmonyPostfix]
        public static void Postfix(PlayerExpression __instance, bool isLeft, EyeSettings __result)
        {
            if (!WinkAnim.TryGet(__instance, out float amt, out WinkStyle style) || amt <= 0f) return;
            var closed = WinkState.Closed;
            if (closed == null || __result == null) return;

            var expressions = __instance.expressions;
            int blink = WinkConfig.BlinkSlot;
            if (expressions == null || blink >= expressions.Count) return;

            float total = 0f;
            for (int i = 0; i < expressions.Count; i++) total += expressions[i].weight;

            float w4 = expressions[blink]?.weight ?? 0f;
            if (w4 > 0.5f && total > 0.001f)
            {
                float rest = total - w4;
                var v4 = isLeft ? expressions[blink]!.leftEye : expressions[blink]!.rightEye;
                if (rest > 0.5f && v4 != null)
                {
                    __result.upperLidClosedPercent = (__result.upperLidClosedPercent * total - v4.upperLidClosedPercent * w4) / rest;
                    __result.lowerLidClosedPercent = (__result.lowerLidClosedPercent * total - v4.lowerLidClosedPercent * w4) / rest;
                    __result.upperLidAngle = (__result.upperLidAngle * total - v4.upperLidAngle * w4) / rest;
                    __result.lowerLidAngle = (__result.lowerLidAngle * total - v4.lowerLidAngle * w4) / rest;
                    __result.pupilSize = (__result.pupilSize * total - v4.pupilSize * w4) / rest;
                }
            }

            bool winkEye = isLeft == WinkConfig.WinkLeftEye.Value;
            bool seductive = style == WinkStyle.Seductive;
            float fLids = winkEye ? amt : (seductive ? amt * WinkConfig.SultryLid.Value : 0f);
            float fRest = winkEye ? amt : 0f;

            __result.upperLidClosedPercent = Mathf.Lerp(__result.upperLidClosedPercent, closed.upperLidClosedPercent, fLids);
            __result.lowerLidClosedPercent = Mathf.Lerp(__result.lowerLidClosedPercent, closed.lowerLidClosedPercent, fLids);
            __result.upperLidAngle = Mathf.Lerp(__result.upperLidAngle, closed.upperLidAngle, fRest);
            __result.lowerLidAngle = Mathf.Lerp(__result.lowerLidAngle, closed.lowerLidAngle, fRest);
            __result.pupilSize = Mathf.Lerp(__result.pupilSize, closed.pupilSize, fRest);
        }
    }

    // Our [PunRPC]s ride PunManager's stable, shared PhotonView - attach the component the moment
    // PunManager exists, on every client.
    [HarmonyPatch(typeof(PunManager), "Awake")]
    internal static class PunManagerWinkPatch
    {
        [HarmonyPostfix]
        public static void Postfix(PunManager __instance)
        {
            if (__instance.GetComponent<WinkNet>() == null)
                __instance.gameObject.AddComponent<WinkNet>();
        }
    }
}
