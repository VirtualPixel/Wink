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
        while (clock.Advance(Frame, previewUp))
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
        while (clock.Advance(Frame, previewUp: true)) Assert.Equal(WinkStyle.Seductive, clock.Style);
    }

    [Fact]
    public void ThePreviewWinkWaitsForTheDollToFinishRising()
    {
        var clock = new WinkClock(WinkStyle.Normal, 0.4f, 0f, 0f, waitForPreviewUp: true);
        for (int i = 0; i < 120; i++)
        {
            Assert.True(clock.Advance(Frame, previewUp: false));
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
}
