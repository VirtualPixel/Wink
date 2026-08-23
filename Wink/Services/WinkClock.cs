using UnityEngine;

namespace Wink
{
    internal enum WinkStyle { Normal = 0, Seductive = 1 }

    // The phases one wink goes through, with no game objects in sight so Wink.Tests can compile it
    // straight in. Everything Unity-shaped (which face this is, whether the preview doll has finished
    // rising) is handed in by WinkAnim each tick.
    internal class WinkClock
    {
        private bool _waitUp;
        private float _leadIn;
        private float _timer;
        private readonly float _duration;
        private float _hold;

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

        // Returns false once the wink is spent, at which point the caller drops the clock.
        public bool Advance(float dt, bool previewUp)
        {
            // Preview only: hold the wink open until the doll has finished rising to full size, so it
            // never starts winking mid-pop-up. The in-world avatar never waits, so the wink others see
            // stays instant.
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

            return false;
        }
    }
}
