using UnityEngine;

public class FeedbackWorkshop : FeedbackRaw
{
    public override float RollScore(float shown, int target)
    {
        // TODO 1: Licznik ma "dobiegać" do wyniku zamiast skakać do niego od razu
        // Dostępne: `shown`, `target`, `scoreRollSpeed`, `Time.deltaTime`
        return target;
    }

    public override float PopupScale(float age)
    {
        // TODO 2a: Napis wskakuje powiększony (`popStartScale`) i w czasie `popDuration` wraca do skali 1
        // Dostępne: `age`, `popDuration`, `popStartScale`, `Mathf.Clamp01`, `Mathf.LerpUnclamped`
        // TODO 2b: Dodaj sprężynkę, czyli lekkie przestrzelenie poniżej 1 (wymaga TODO 2a)
        // Dostępne: `EaseOutBack`
        return 1f;
    }

    public override float PopupAlpha(float age)
    {
        // TODO 3: Napis ma płynnie znikać od `fadeStart` do `popupLife`, zamiast zniknąć nagle
        // Dostępne: `age`, `fadeStart`, `popupLife`, `Mathf.InverseLerp`
        return 1f;
    }

    public override float BeatPulse(float time, float beatDuration)
    {
        // TODO 4: 1 dokładnie na uderzeniu metronomu i szybki spadek do 0 (faza: 0 = uderzenie, 1 = tuż przed następnym)
        // Dostępne: `time`, `beatDuration`, `pulseSharpness`, `Mathf.Repeat`, `Mathf.Exp`
        return 0f;
    }

    public override float ShakeOffset(float shakeTimeLeft)
    {
        // TODO 5: Pad trzęsie się na boki coraz słabiej, aż do zatrzymania
        // Dostępne: `shakeTimeLeft`, `shakeDuration`, `shakeFrequency`, `shakeAmplitude`, `Mathf.Sin`
        return 0f;
    }

    public override string ComboText(int combo)
    {
        // TODO 6: Zwróć np. "COMBO x5", ale dopiero od `minCombo` trafień z rzędu
        // Dostępne: `combo`, `minCombo`
        return "";
    }

    public override string TimingText(float errorMs)
    {
        // TODO 7: "w punkt!" gdy błąd jest mniejszy niż `onTimeMs`, w przeciwnym razie np. "40 ms za późno"
        // Dostępne: `errorMs` (ujemny = za wcześnie), `onTimeMs`, `Mathf.Abs`
        return "";
    }

    public override int SparkCount(Rating rating, int combo)
    {
        if (rating == Rating.Perfect) return perfectSparks;
        if (rating == Rating.Good) return goodSparks;
        // TODO 8 (Bonus): Im dłuższe combo, tym więcej iskier, ale z limitem
        // Dostępne: `combo`, `sparksPerCombo`, `maxComboBonus`, `Mathf.Min`
        return 0;
    }
}
