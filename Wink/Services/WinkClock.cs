using UnityEngine;

namespace Wink
{
    internal enum WinkStyle { Normal = 0, Seductive = 1 }

    // The phases one wink goes through, with no game objects in sight so Wink.Tests can compile it
    // straight in. Everything Unity-shaped (which face this is, whether the preview doll has finished
    // rising, what the blink slot weighs) is handed in by WinkAnim each tick.
    internal class WinkClock
    {
        // How long a spent wink may hang around waiting for the blink slot to drain. The vanilla decay
        // is a Mathf.Lerp toward 0 at 5/sec, so a full-weight blink is gone inside 1.1s; the cap only
        // matters for a face whose Update stopped running mid-wink, like a player who just died.
        private const float FadeCap = 2f;

        private bool _waitUp;
        private float _leadIn;
        private float _timer;
        private readonly float _duration;
        private float _hold;
        private float _fade;
        private float _prevBlink = float.MaxValue;

        public WinkClock(WinkStyle style, float duration, float leadIn, float hold, bool waitForPreviewUp)
        {
            Style = style;
            _duration = duration;
            _timer = duration;
            _leadIn = leadIn;
            _hold = hold;
            _waitUp = waitForPreviewUp;
        }

        public WinkStyle Style { get; }

        // 0 open, 1 shut. Read by the blend patch every frame the face is drawn.
        public float Amount { get; private set; }

        // Returns false once the wink is spent and the blink it broadcast has drained, at which point
        // the caller drops the clock.
        public bool Advance(float dt, bool previewUp, float blinkWeight, bool blinkStopping)
        {
            // Preview only: hold the wink open until the doll has finished rising to full size, so it
            // never starts winking mid-pop-up. The in-world avatar never waits, so the wink others see
            // stays instant.
            float prevBlink = _prevBlink;
            _prevBlink = blinkWeight;

            if (_waitUp)
            {
                if (!previewUp) { Amount = 0f; return true; }
                _waitUp = false;
            }

            // Lead-in: a beat of held-open face once the preview is up, before the wink starts.
            if (_leadIn > 0f) { _leadIn -= dt; Amount = 0f; return true; }

            // The wink: 0 (open) -> 1 (shut) -> 0 (open) across the duration.
            if (_timer > 0f)
            {
                _timer -= dt;
                if (_timer > 0f) { Amount = Mathf.Sin(Mathf.PI * (1f - _timer / _duration)); return true; }
                Amount = 0f;
            }

            // Hold: keep the face open for a beat after the wink before letting it expire.
            if (_hold > 0f) { _hold -= dt; Amount = 0f; return true; }

            // Spent, but on every receiver the vanilla blink we sent for unmodded players is still
            // decaying. Drop the clock here and the blend stops cancelling that blink, so both eyes
            // fall a third shut for a few frames and the wink ends on a stray blink. Stay alive, eyes
            // open, until the slot is spent.
            Amount = 0f;
            _fade += dt;
            return _fade < FadeCap && WinkBlend.BlinkStillFading(blinkWeight, prevBlink, blinkStopping);
        }
    }
}
