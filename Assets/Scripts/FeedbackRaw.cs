using UnityEngine;

public enum Rating { Miss, Good, Perfect }

// Wszystkie obliczenia informacji zwrotnej w jednym miejscu. RhythmPad pyta tę klasę,
// jak szybko ma rosnąć licznik, jak duży ma być napis, jak mocno trząść padem itd.
// Uzupełniacie FeedbackWorkshop. Klawisz Tab w grze przełącza na gotową wersję do porównania.
public abstract class FeedbackRaw
{
    public static bool UseCompleted;
    static readonly FeedbackRaw Workshop = new FeedbackWorkshop();
    static readonly FeedbackRaw Completed = new FeedbackWorkshopCompleted();
    public static FeedbackRaw Current => UseCompleted ? Completed : Workshop;

    // licznik punktów
    protected float scoreRollSpeed = 400f;   // punktów na sekundę

    // napis PERFECT / GOOD / MISS
    protected float popDuration = 0.25f;     // ile trwa "wskoczenie" napisu
    protected float popStartScale = 1.7f;    // od jakiej skali startuje
    protected float fadeStart = 0.6f;        // od kiedy zaczyna znikać
    protected float popupLife = 0.9f;        // kiedy znika całkiem

    // puls w rytm metronomu
    protected float pulseSharpness = 6f;     // im więcej, tym krótszy błysk

    // potrząśnięcie padu po MISS
    protected float shakeDuration = 0.35f;
    protected float shakeFrequency = 70f;
    protected float shakeAmplitude = 20f;    // w pikselach

    // teksty
    protected int minCombo = 2;
    protected float onTimeMs = 15f;          // poniżej tego błędu piszemy "w punkt!"

    // iskry
    protected int perfectSparks = 40, goodSparks = 20;
    protected int sparksPerCombo = 4, maxComboBonus = 10;

    public float PopupLife => popupLife;
    public float ShakeDuration => shakeDuration;

    // Funkcja wygładzająca: dochodzi do 1 z lekkim przestrzeleniem, jak sprężynka.
    protected static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3) + c1 * Mathf.Pow(t - 1f, 2);
    }

    // Wartość licznika wyświetlana w tej klatce.
    public abstract float RollScore(float shown, int target);

    // Skala napisu oceny, age = sekundy od pojawienia się.
    public abstract float PopupScale(float age);

    // Przezroczystość napisu oceny (1 = widoczny, 0 = niewidoczny).
    public abstract float PopupAlpha(float age);

    // 1 dokładnie na uderzeniu metronomu, potem spada do 0 aż do następnego.
    public abstract float BeatPulse(float time, float beatDuration);

    // Przesunięcie padu w poziomie, shakeTimeLeft maleje od shakeDuration do 0.
    public abstract float ShakeOffset(float shakeTimeLeft);

    public abstract string ComboText(int combo);

    // errorMs < 0 = za wcześnie, > 0 = za późno
    public abstract string TimingText(float errorMs);

    public abstract int SparkCount(Rating rating, int combo);
}
