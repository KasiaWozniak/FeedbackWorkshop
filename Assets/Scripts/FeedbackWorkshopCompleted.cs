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

    public override void PlayHitEffect(ParticleSystem sparks, Rating rating, Color color)
    {
        var main = sparks.main;
        var settings = new ParticleSystem.EmitParams { startColor = color, applyShapeToPosition = true };

        if (rating == Rating.Perfect)
        {
            main.startSpeedMultiplier = perfectSpeed;
            sparks.Emit(settings, perfectSparks);
        }
        else if (rating == Rating.Good)
        {
            main.startSpeedMultiplier = 1f;
            sparks.Emit(settings, goodSparks);
        }
        else
        {
            settings.startColor = Color.gray;
            settings.startSize = 0.2f;
            for (int i = 0; i < missCrumbs; i++)
            {
                // każdy okruch dostaje własną, niewielką prędkość, więc wypuszczamy je pojedynczo
                settings.velocity = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-1f, 0.5f), 0);
                sparks.Emit(settings, 1);
            }
        }
    }
}
