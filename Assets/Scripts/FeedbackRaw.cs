using UnityEngine;

public enum Rating { Miss, Good, Perfect }

// Wszystkie obliczenia informacji zwrotnej w jednym miejscu. RhythmPad pyta tę klasę,
// jak szybko ma rosnąć licznik, jak duży ma być napis i jakie cząsteczki wypuścić.
// Uzupełniacie FeedbackWorkshop. Klawisz Tab w grze przełącza na gotową wersję do porównania.
public abstract class FeedbackRaw
{
    public static bool UseCompleted;
    static readonly FeedbackRaw Workshop = new FeedbackWorkshop();
    static readonly FeedbackRaw Completed = new FeedbackWorkshopCompleted();
    public static FeedbackRaw Current => UseCompleted ? Completed : Workshop;

    // licznik i słupek punktów
    protected float scoreRollSpeed = 400f;   // punktów na sekundę

    // napis PERFECT / GOOD / MISS
    protected float popDuration = 0.25f;     // ile trwa "wskoczenie" napisu
    protected float popStartScale = 1.7f;    // od jakiej skali startuje
    protected float fadeStart = 0.6f;        // od kiedy zaczyna znikać
    protected float popupLife = 0.9f;        // kiedy znika całkiem

    // cząsteczki
    protected int goodSparks = 20;
    protected int perfectSparks = 50;
    protected float perfectSpeed = 1.6f;     // mnożnik prędkości iskier przy PERFECT
    protected int missCrumbs = 8;

    public float PopupLife => popupLife;

    // Funkcja wygładzająca: dochodzi do 1 z lekkim przestrzeleniem, jak sprężynka.
    protected static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3) + c1 * Mathf.Pow(t - 1f, 2);
    }

    // Wartość punktów wyświetlana w tej klatce (licznik u góry i słupek po lewej).
    public abstract float RollScore(float shown, int target);

    // Skala napisu oceny, age = sekundy od pojawienia się.
    public abstract float PopupScale(float age);

    // Przezroczystość napisu oceny (1 = widoczny, 0 = niewidoczny).
    public abstract float PopupAlpha(float age);

    // Wywoływane przy każdym wciśnięciu. `sparks` to ParticleSystem z Assets/Resources/Sparks.prefab,
    // ustawiony już w środku padu, a `color` to kolor oceny.
    public abstract void PlayHitEffect(ParticleSystem sparks, Rating rating, Color color);
}
