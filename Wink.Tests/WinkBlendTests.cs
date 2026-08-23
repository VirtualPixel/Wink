using Xunit;

namespace Wink.Tests;

public class WinkBlendTests
{
    // Neutral face, the closed-eyes face, and what the vanilla blend hands us when the blink
    // slot (weight 60) is mixed into neutral (weight 100).
    private static readonly LidPose Open = new() { UpperClosed = 10f, LowerClosed = 5f, UpperAngle = 2f, LowerAngle = -3f, Pupil = 1f };
    private static readonly LidPose Shut = new() { UpperClosed = 80f, LowerClosed = 40f, UpperAngle = 12f, LowerAngle = 6f, Pupil = 0.6f };
    private const float BlinkWeight = 60f;
    private const float TotalWeight = 160f;

    private static LidPose Blended() => new()
    {
        UpperClosed = (Open.UpperClosed * 100f + Shut.UpperClosed * BlinkWeight) / TotalWeight,
        LowerClosed = (Open.LowerClosed * 100f + Shut.LowerClosed * BlinkWeight) / TotalWeight,
        UpperAngle = (Open.UpperAngle * 100f + Shut.UpperAngle * BlinkWeight) / TotalWeight,
        LowerAngle = (Open.LowerAngle * 100f + Shut.LowerAngle * BlinkWeight) / TotalWeight,
        Pupil = (Open.Pupil * 100f + Shut.Pupil * BlinkWeight) / TotalWeight,
    };

    private static void AssertPose(LidPose expected, LidPose actual)
    {
        Assert.Equal(expected.UpperClosed, actual.UpperClosed, 3);
        Assert.Equal(expected.LowerClosed, actual.LowerClosed, 3);
        Assert.Equal(expected.UpperAngle, actual.UpperAngle, 3);
        Assert.Equal(expected.LowerAngle, actual.LowerAngle, 3);
        Assert.Equal(expected.Pupil, actual.Pupil, 3);
    }

    [Fact]
    public void BlinkSubtractionIsExact()
    {
        var pose = Blended();
        WinkBlend.SubtractBlink(ref pose, Shut, BlinkWeight, TotalWeight);
        AssertPose(Open, pose);
    }

    [Fact]
    public void OtherEyeKeepsItsFaceWithBlinkRemoved()
    {
        var pose = Blended();
        WinkBlend.Apply(ref pose, Shut, BlinkWeight, TotalWeight, Shut, 0.5f, winkEye: false, seductive: false, sultryLid: 0.4f);
        AssertPose(Open, pose);
    }

    [Fact]
    public void WinkEyeIsShutAtPeak()
    {
        var pose = Open;
        WinkBlend.Apply(ref pose, default, 0f, 100f, Shut, 1f, winkEye: true, seductive: false, sultryLid: 0.4f);
        AssertPose(Shut, pose);
    }

    [Fact]
    public void SeductiveDropsTheOtherLidsOnly()
    {
        var pose = Open;
        WinkBlend.Apply(ref pose, default, 0f, 100f, Shut, 1f, winkEye: false, seductive: true, sultryLid: 0.4f);
        Assert.Equal(10f + (80f - 10f) * 0.4f, pose.UpperClosed, 3);
        Assert.Equal(5f + (40f - 5f) * 0.4f, pose.LowerClosed, 3);
        Assert.Equal(Open.UpperAngle, pose.UpperAngle, 3);
        Assert.Equal(Open.LowerAngle, pose.LowerAngle, 3);
        Assert.Equal(Open.Pupil, pose.Pupil, 3);
    }

    [Fact]
    public void NoBlinkNoWinkLeavesTheFaceAlone()
    {
        var pose = Open;
        WinkBlend.Apply(ref pose, default, 0f, 100f, Shut, 0f, winkEye: true, seductive: false, sultryLid: 0.4f);
        AssertPose(Open, pose);
    }

    [Fact]
    public void ResidueUnderHalfAWeightIsIgnored()
    {
        var pose = Open;
        WinkBlend.SubtractBlink(ref pose, Shut, 0.4f, 100.4f);
        AssertPose(Open, pose);
    }
}
