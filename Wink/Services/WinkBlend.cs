using UnityEngine;

namespace Wink
{
    // The eyelid numbers a wink moves, pulled out of EyeSettings so the math runs without the game
    // loaded (Wink.Tests compiles this file straight in).
    internal struct LidPose
    {
        public float UpperClosed;
        public float LowerClosed;
        public float UpperAngle;
        public float LowerAngle;
        public float Pupil;
    }

    // Draws the wink on top of whatever the vanilla blend produced. If the vanilla blink we
    // broadcast for unmodded players is mixed in (it closes BOTH eyes), subtract it out exactly
    // first - the blend is a plain weighted average and we know the blink slot's data and weight.
    // Then the winking eye travels current -> shut by amount; the other eye keeps its expression,
    // just a little lidded on the seductive style.
    internal static class WinkBlend
    {
        // A slot under this weight is decay residue, not a face worth correcting for.
        private const float MinWeight = 0.5f;

        public static void Apply(ref LidPose pose, in LidPose blink, float blinkWeight, float totalWeight,
            in LidPose closed, float amount, bool winkEye, bool seductive, float sultryLid)
        {
            // Subtract first even at amount 0: WinkClock holds the face open past the end of the wink
            // while the blink drains, and those frames are exactly the ones that need cancelling.
            SubtractBlink(ref pose, blink, blinkWeight, totalWeight);
            if (amount <= 0f) return;
            Wink(ref pose, closed, amount, winkEye, seductive, sultryLid);
        }

        // Whether the blink slot still carries enough weight to drag both eyes shut, and is on its way
        // out rather than being held there. Slot 4 is a real vanilla face someone can hold down, and
        // holding it through a wink leaves it stopped but pinned at full weight - that one is theirs
        // to keep, so only a weight that is actually falling counts as our residue.
        public static bool BlinkStillFading(float blinkWeight, float previousWeight, bool blinkStopping)
            => blinkStopping && blinkWeight > MinWeight && blinkWeight < previousWeight;

        public static void SubtractBlink(ref LidPose pose, in LidPose blink, float blinkWeight, float totalWeight)
        {
            float rest = totalWeight - blinkWeight;
            if (blinkWeight <= MinWeight || rest <= MinWeight) return;
            pose.UpperClosed = (pose.UpperClosed * totalWeight - blink.UpperClosed * blinkWeight) / rest;
            pose.LowerClosed = (pose.LowerClosed * totalWeight - blink.LowerClosed * blinkWeight) / rest;
            pose.UpperAngle = (pose.UpperAngle * totalWeight - blink.UpperAngle * blinkWeight) / rest;
            pose.LowerAngle = (pose.LowerAngle * totalWeight - blink.LowerAngle * blinkWeight) / rest;
            pose.Pupil = (pose.Pupil * totalWeight - blink.Pupil * blinkWeight) / rest;
        }

        public static void Wink(ref LidPose pose, in LidPose closed, float amount, bool winkEye, bool seductive, float sultryLid)
        {
            float lids = winkEye ? amount : (seductive ? amount * sultryLid : 0f);
            float rest = winkEye ? amount : 0f;
            pose.UpperClosed = Mathf.Lerp(pose.UpperClosed, closed.UpperClosed, lids);
            pose.LowerClosed = Mathf.Lerp(pose.LowerClosed, closed.LowerClosed, lids);
            pose.UpperAngle = Mathf.Lerp(pose.UpperAngle, closed.UpperAngle, rest);
            pose.LowerAngle = Mathf.Lerp(pose.LowerAngle, closed.LowerAngle, rest);
            pose.Pupil = Mathf.Lerp(pose.Pupil, closed.Pupil, rest);
        }
    }
}
