using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RhythmPad : MonoBehaviour
{
    const float Bpm = 100f;
    const float Beat = 60f / Bpm;
    const float PerfectMs = 60f, GoodMs = 150f;
    const int PerfectPoints = 100, GoodPoints = 50;
    const float BarGoal = 2000f; // tyle punktów wypełnia cały słupek

    [SerializeField] Image pad;
    [SerializeField] Image barFill;
    [SerializeField] Text scoreText;
    [SerializeField] Text ratingText;
    [SerializeField] Text versionText;
    [SerializeField] ParticleSystem sparks;

    [SerializeField] Color padColor = new Color(0.30f, 0.45f, 1f);
    [SerializeField] Color perfectColor = new Color(1f, 0.82f, 0.25f);
    [SerializeField] Color goodColor = new Color(0.31f, 0.89f, 1f);
    [SerializeField] Color missColor = new Color(1f, 0.30f, 0.43f);

    int _score;
    float _time, _shownScore, _ratingAge = 99f;
    Color _ratingColor;

    void Update()
    {
        var feedback = FeedbackRaw.Current;
        float dt = Time.deltaTime;
        _time += dt;

        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb != null && kb.tabKey.wasPressedThisFrame) FeedbackRaw.UseCompleted = !FeedbackRaw.UseCompleted;
        if ((kb != null && kb.spaceKey.wasPressedThisFrame) || (mouse != null && mouse.leftButton.wasPressedThisFrame)) Hit();

        // TODO 1: licznik i słupek
        _shownScore = feedback.RollScore(_shownScore, _score);
        scoreText.text = Mathf.RoundToInt(_shownScore).ToString();
        barFill.fillAmount = _shownScore / BarGoal;

        // puls padu pokazuje graczowi rytm
        float phase = Mathf.Repeat(_time, Beat) / Beat;
        float pulse = Mathf.Exp(-phase * 6f);
        pad.transform.localScale = Vector3.one * (1f + 0.08f * pulse);
        pad.color = Color.Lerp(padColor, Color.white, 0.35f * pulse);

        // TODO 2 i 3: napis oceny
        _ratingAge += dt;
        bool visible = _ratingAge < feedback.PopupLife;
        ratingText.enabled = visible;
        if (visible)
        {
            float scale = feedback.PopupScale(_ratingAge);
            ratingText.transform.localScale = new Vector3(scale, scale, 1);
            var color = _ratingColor;
            color.a = feedback.PopupAlpha(_ratingAge);
            ratingText.color = color;
        }

        versionText.text = (FeedbackRaw.UseCompleted ? "Kod: gotowy" : "Kod: warsztat") + "   [Tab]";
    }

    void Hit()
    {
        // błąd względem najbliższego uderzenia rytmu
        float t = Mathf.Repeat(_time, Beat);
        float errorMs = (t < Beat / 2f ? t : t - Beat) * 1000f;
        float abs = Mathf.Abs(errorMs);
        var rating = abs <= PerfectMs ? Rating.Perfect : abs <= GoodMs ? Rating.Good : Rating.Miss;

        if (rating == Rating.Perfect) _score += PerfectPoints;
        if (rating == Rating.Good) _score += GoodPoints;

        _ratingColor = rating == Rating.Perfect ? perfectColor : rating == Rating.Good ? goodColor : missColor;
        ratingText.text = rating.ToString().ToUpper();
        _ratingAge = 0f;

        // TODO 4: cząsteczki
        FeedbackRaw.Current.PlayHitEffect(sparks, rating, _ratingColor);
    }
}
