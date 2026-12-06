using UnityEngine;

public class FeedbackWorkshopCompleted : FeedbackRaw
{
    public override float RollScore(float shown, int target)
    {
        return Mathf.MoveTowards(shown, target, scoreRollSpeed * Time.deltaTime);
    }

    public override float PopupScale(float age)
    {
        float t = Mathf.Clamp01(age / popDuration);
        return Mathf.LerpUnclamped(popStartScale, 1f, EaseOutBack(t));
    }

    public override float PopupAlpha(float age)
    {
        return 1f - Mathf.InverseLerp(fadeStart, popupLife, age);
    }

    public override float BeatPulse(float time, float beatDuration)
    {
        float phase = Mathf.Repeat(time, beatDuration) / beatDuration;
        return Mathf.Exp(-phase * pulseSharpness);
    }

    public override float ShakeOffset(float shakeTimeLeft)
    {
        return Mathf.Sin(shakeTimeLeft * shakeFrequency) * shakeAmplitude * shakeTimeLeft / shakeDuration;
    }

    public override string ComboText(int combo)
    {
        return combo >= minCombo ? "COMBO x" + combo : "";
    }

    public override string TimingText(float errorMs)
    {
        if (Mathf.Abs(errorMs) < onTimeMs) return "w punkt!";
        return $"{Mathf.Abs(errorMs):0} ms " + (errorMs < 0 ? "za wcześnie" : "za późno");
    }

    public override int SparkCount(Rating rating, int combo)
    {
        int bonus = Mathf.Min(combo, maxComboBonus) * sparksPerCombo;
        if (rating == Rating.Perfect) return perfectSparks + bonus;
        if (rating == Rating.Good) return goodSparks + bonus;
        return 0;
    }
}
