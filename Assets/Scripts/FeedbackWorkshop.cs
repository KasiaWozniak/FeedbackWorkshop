using UnityEngine;

public class FeedbackWorkshop : FeedbackRaw
{
    public override float RollScore(float shown, int target)
    {
        // TODO 1: Licznik i słupek punktów mają "dobiegać" do wyniku zamiast skakać do niego od razu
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

    public override void PlayHitEffect(ParticleSystem sparks, Rating rating, Color color)
    {
        // TODO 4a: Przy GOOD wypuść `goodSparks` iskier w kolorze oceny
        // Dostępne: `sparks.Emit(ustawienia, liczba)`, `new ParticleSystem.EmitParams { startColor = color, applyShapeToPosition = true }`
        // TODO 4b: Przy PERFECT wypuść więcej iskier (`perfectSparks`) i niech lecą szybciej (pamiętaj o przywróceniu prędkości przy GOOD)
        // Dostępne: `perfectSparks`, `perfectSpeed`, `var main = sparks.main;`, `main.startSpeedMultiplier`
        // TODO 4c (Bonus): Przy MISS niech z padu spadnie kilka szarych "okruchów" zamiast iskier
        // Dostępne: `missCrumbs`, `EmitParams.velocity`, `EmitParams.startSize`, `Color.gray`, `Random.Range`
        // TODO 5 (Bonus, bez kodu): Otwórz Assets/Resources/Sparks.prefab i zmień wygląd iskier w inspektorze,
        // np. kształt w module Shape, ruch w module Noise albo ślady w module Trails
    }
}
