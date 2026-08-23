using System;
using Xunit;

namespace Wink.Tests;

public class WinkClockTests
{
    private const float Frame = 1f / 60f;

    // Runs the clock to exhaustion and reports what it did on the way.
    private static (float Elapsed, float Peak, float FirstShut, float LastShut) Run(WinkClock clock, bool previewUp = true)
    {
        float elapsed = 0f, peak = 0f, firstShut = -1f, lastShut = -1f;
        while (clock.Advance(Frame, previewUp, blinkWeight: 0f, blinkStopping: false))
        {
            elapsed += Frame;
            peak = MathF.Max(peak, clock.Amount);
            if (clock.Amount > 0f)
            {
                if (firstShut < 0f) firstShut = elapsed;
                lastShut = elapsed;
            }
        }
        return (elapsed, peak, firstShut, lastShut);
    }

    [Fact]
    public void TheEyeShutsAllTheWayAndOpensAgain()
    {
        var clock = new WinkClock(WinkStyle.Normal, 0.4f, 0f, 0f, waitForPreviewUp: false);
        var run = Run(clock);
        Assert.True(run.Peak > 0.99f, $"peak was {run.Peak}");
        Assert.Equal(0f, clock.Amount);
        Assert.InRange(run.Elapsed, 0.4f - 2f * Frame, 0.4f + Frame);
    }

    [Fact]
    public void TheStyleSurvivesTheWholeWink()
    {
        var clock = new WinkClock(WinkStyle.Seductive, 0.3f, 0f, 0f, waitForPreviewUp: false);
        while (clock.Advance(Frame, previewUp: true, blinkWeight: 0f, blinkStopping: false))
            Assert.Equal(WinkStyle.Seductive, clock.Style);
    }

    [Fact]
    public void ThePreviewWinkWaitsForTheDollToFinishRising()
    {
        var clock = new WinkClock(WinkStyle.Normal, 0.4f, 0f, 0f, waitForPreviewUp: true);
        for (int i = 0; i < 120; i++)
        {
            Assert.True(clock.Advance(Frame, previewUp: false, blinkWeight: 0f, blinkStopping: false));
            Assert.Equal(0f, clock.Amount);
        }
        var run = Run(clock);
        Assert.True(run.Peak > 0.99f, $"peak was {run.Peak}");
    }

    [Fact]
    public void LeadInAndHoldPadTheWinkWithAnOpenFace()
    {
        var clock = new WinkClock(WinkStyle.Normal, 0.2f, leadIn: 0.3f, hold: 0.25f, waitForPreviewUp: false);
        var run = Run(clock);
        Assert.InRange(run.FirstShut, 0.3f, 0.3f + 2f * Frame);
        Assert.InRange(run.Elapsed - run.LastShut, 0.25f, 0.25f + 4f * Frame);
    }

    [Fact]
    public void TheClockOutlivesTheWinkUntilTheBroadcastBlinkDrains()
    {
        // What the receiving client sees: WinkNet flashes the vanilla blink at weight 100 and stops it
        // 0.3s later, and from there the game lerps the slot toward 0 at 5/sec. A default normal wink
        // is over at 0.35s with the slot still worth about 60, which is enough to pull both eyes a
        // third shut. Let go of the clock there and the blend stops cancelling it: the wink ends on a
        // stray blink.
        var clock = new WinkClock(WinkStyle.Normal, 0.35f, 0f, 0f, waitForPreviewUp: false);
        float blink = 0f, t = 0f;
        bool alive = true;
        while (alive && t < 5f)
        {
            bool stopping = t >= 0.3f;
            blink = Lerp(blink, stopping ? 0f : 100f, Frame * 5f);
            alive = clock.Advance(Frame, previewUp: true, blink, stopping);
            t += Frame;
        }

        Assert.False(alive);
        Assert.True(blink <= 0.5f, $"clock let go at {t:0.00}s with the blink still worth {blink:0.0}");
    }

    [Fact]
    public void AHeldExpressionIsNotTreatedAsResidue()
    {
        // Slot 4 is a real vanilla face someone can hold down. Only a slot the sender has stopped is
        // ours to cancel, so a held one must not stretch the clock out.
        var clock = new WinkClock(WinkStyle.Normal, 0.35f, 0f, 0f, waitForPreviewUp: false);
        float t = 0f;
        while (clock.Advance(Frame, previewUp: true, blinkWeight: 100f, blinkStopping: false)) t += Frame;
        Assert.InRange(t, 0.35f - 2f * Frame, 0.35f + Frame);
    }

    [Fact]
    public void ABlinkThatCrawlsDownForeverDoesNotKeepTheClockForever()
    {
        // Pathological case: the slot keeps falling but never gets anywhere. The cap ends it.
        var clock = new WinkClock(WinkStyle.Normal, 0.35f, 0f, 0f, waitForPreviewUp: false);
        float t = 0f, blink = 100f;
        while (t < 30f && clock.Advance(Frame, previewUp: true, blink, blinkStopping: true))
        {
            blink -= 0.0001f;
            t += Frame;
        }
        Assert.InRange(t, 0.35f, 0.35f + 2f + 2f * Frame);
    }

    [Fact]
    public void AStoppedButStillPinnedSlotIsNotTreatedAsResidue()
    {
        // Hold vanilla expression 4 through a wink and our own stop marks the slot stopped while the
        // player keeps it pinned at full weight. That face is theirs; only a falling weight is ours.
        var clock = new WinkClock(WinkStyle.Normal, 0.35f, 0f, 0f, waitForPreviewUp: false);
        float t = 0f;
        while (clock.Advance(Frame, previewUp: true, blinkWeight: 100f, blinkStopping: true)) t += Frame;
        Assert.InRange(t, 0.35f - 2f * Frame, 0.35f + Frame);
    }

    private static float Lerp(float a, float b, float f) => a + (b - a) * MathF.Min(MathF.Max(f, 0f), 1f);
}
