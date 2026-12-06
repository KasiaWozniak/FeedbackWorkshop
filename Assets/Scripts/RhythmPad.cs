using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Scena warsztatu: jeden okrągły pad na środku ekranu i metronom.
// Gracz wciska spację (albo klika) w rytm, a gra ocenia trafienie i pokazuje informację zwrotną.
// Wszystkie liczby efektów pochodzą z FeedbackRaw.Current, więc ten plik można zostawić w spokoju.
public class RhythmPad : MonoBehaviour
{
    const float Bpm = 100f;
    const float Beat = 60f / Bpm;
    const float PerfectMs = 60f, GoodMs = 150f;
    const int PerfectPoints = 100, GoodPoints = 50;

    static readonly Color BackgroundColor = new Color(0.08f, 0.05f, 0.17f);
    static readonly Color PadColor = new Color(0.30f, 0.45f, 1f);
    static readonly Color PerfectColor = new Color(1f, 0.82f, 0.25f);
    static readonly Color GoodColor = new Color(0.31f, 0.89f, 1f);
    static readonly Color MissColor = new Color(1f, 0.30f, 0.43f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => new GameObject("RhythmPad").AddComponent<RhythmPad>();

    AudioSource _metronome;
    Camera _camera;
    ParticleSystem _sparks;
    RectTransform _canvas, _pad, _popup;
    Image _padImage;
    Text _scoreText, _label, _info, _version;
    Sprite _circle;
    Font _font;

    int _score, _combo;
    float _shownScore, _shake, _popupAge = 99f;
    Color _ratingColor;

    void Awake()
    {
        _font = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Arial" }, 64);
        _circle = MakeCircle(256);
        BuildCamera();
        BuildUI();

        // Iskry to zwykły ParticleSystem zapisany jako prefab w Assets/Resources/Sparks.prefab.
        // Jego wygląd (kolory, prędkość, grawitację) zmienia się w inspektorze, bez kodu.
        _sparks = Instantiate(Resources.Load<ParticleSystem>("Sparks"));

        _metronome = gameObject.AddComponent<AudioSource>();
        _metronome.clip = MakeClick();
        _metronome.loop = true;
        _metronome.Play();
    }

    void Update()
    {
        var feedback = FeedbackRaw.Current;
        float dt = Time.deltaTime;

        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb != null && kb.tabKey.wasPressedThisFrame) FeedbackRaw.UseCompleted = !FeedbackRaw.UseCompleted;
        if ((kb != null && kb.spaceKey.wasPressedThisFrame) || (mouse != null && mouse.leftButton.wasPressedThisFrame)) Hit();

        // TODO 1: licznik
        _shownScore = feedback.RollScore(_shownScore, _score);
        _scoreText.text = Mathf.RoundToInt(_shownScore).ToString();

        // TODO 4: puls w rytm, TODO 5: potrząśnięcie
        float pulse = feedback.BeatPulse(_metronome.time, Beat);
        _pad.localScale = Vector3.one * (1f + 0.08f * pulse);
        _padImage.color = Color.Lerp(PadColor, Color.white, 0.35f * pulse);
        _shake = Mathf.Max(0f, _shake - dt);
        _pad.anchoredPosition = new Vector2(feedback.ShakeOffset(_shake), 0);

        // TODO 2 i 3: napis oceny
        _popupAge += dt;
        bool popupVisible = _popupAge < feedback.PopupLife;
        _popup.gameObject.SetActive(popupVisible);
        if (popupVisible)
        {
            float scale = feedback.PopupScale(_popupAge);
            float alpha = feedback.PopupAlpha(_popupAge);
            _popup.localScale = new Vector3(scale, scale, 1);
            _label.color = WithAlpha(_ratingColor, alpha);
            _info.color = WithAlpha(Color.white, alpha);
        }

        _version.text = (FeedbackRaw.UseCompleted ? "Kod: gotowy" : "Kod: warsztat") + "   [Tab]";
    }

    void Hit()
    {
        var feedback = FeedbackRaw.Current;

        // błąd względem najbliższego uderzenia metronomu
        float t = _metronome.time;
        float errorMs = (t < Beat / 2f ? t : t - Beat) * 1000f;
        float abs = Mathf.Abs(errorMs);
        var rating = abs <= PerfectMs ? Rating.Perfect : abs <= GoodMs ? Rating.Good : Rating.Miss;

        if (rating == Rating.Miss)
        {
            _combo = 0;
            _shake = feedback.ShakeDuration;
        }
        else
        {
            _combo++;
            _score += rating == Rating.Perfect ? PerfectPoints : GoodPoints;
        }

        _ratingColor = rating == Rating.Perfect ? PerfectColor : rating == Rating.Good ? GoodColor : MissColor;
        _label.text = rating.ToString().ToUpper();
        _info.text = (feedback.TimingText(errorMs) + "   " + feedback.ComboText(_combo)).Trim();
        _popupAge = 0f;

        EmitSparks(feedback.SparkCount(rating, _combo), _ratingColor);
    }

    void EmitSparks(int count, Color color)
    {
        if (count <= 0) return;
        // iskry startują ze środka padu, trochę bliżej kamery niż kanwa
        _sparks.transform.position = _pad.position + Vector3.back;
        var settings = new ParticleSystem.EmitParams { startColor = color, applyShapeToPosition = true };
        _sparks.Emit(settings, count);
    }

    // budowanie sceny

    // Kamera ortograficzna: 1 jednostka świata = 100 pikseli kanwy (1080 px wysokości = 10,8 jednostki).
    void BuildCamera()
    {
        _camera = new GameObject("Camera").AddComponent<Camera>();
        _camera.orthographic = true;
        _camera.orthographicSize = 5.4f;
        _camera.transform.position = new Vector3(0, 0, -10);
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = BackgroundColor;
        _camera.depth = 10; // rysuje się po ewentualnej domyślnej kamerze ze sceny
        if (FindFirstObjectByType<AudioListener>() == null) _camera.gameObject.AddComponent<AudioListener>();
    }

    // Kanwa w trybie Screen Space Camera (a nie Overlay), bo tylko wtedy
    // ParticleSystem może się rysować nad interfejsem.
    void BuildUI()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = _camera;
        canvas.planeDistance = 10; // kanwa leży na z = 0
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;
        _canvas = (RectTransform)go.transform;

        _padImage = MakeImage(_canvas, _circle, PadColor, Vector2.zero, new Vector2(300, 300));
        _pad = _padImage.rectTransform;

        _popup = new GameObject("Popup", typeof(RectTransform)).GetComponent<RectTransform>();
        _popup.SetParent(_canvas, false);
        _popup.anchoredPosition = new Vector2(0, 280);
        _label = MakeText(_popup, "", 90, Vector2.zero);
        _info = MakeText(_popup, "", 32, new Vector2(0, -75));
        _popup.gameObject.SetActive(false);

        _scoreText = MakeText(_canvas, "0", 72, new Vector2(0, 450));
        MakeText(_canvas, "Wciskaj spację w rytm metronomu", 28, new Vector2(0, -420)).color = new Color(1, 1, 1, 0.5f);
        _version = MakeText(_canvas, "", 24, new Vector2(-760, -500));
        _version.color = new Color(1, 1, 1, 0.5f);
    }

    Image MakeImage(Transform parent, Sprite sprite, Color color, Vector2 pos, Vector2 size)
    {
        var img = new GameObject("Image", typeof(RectTransform)).AddComponent<Image>();
        img.transform.SetParent(parent, false);
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        img.rectTransform.anchoredPosition = pos;
        img.rectTransform.sizeDelta = size;
        return img;
    }

    Text MakeText(Transform parent, string text, int size, Vector2 pos)
    {
        var t = new GameObject("Text", typeof(RectTransform)).AddComponent<Text>();
        t.transform.SetParent(parent, false);
        t.font = _font;
        t.text = text;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.rectTransform.anchoredPosition = pos;
        return t;
    }

    static Color WithAlpha(Color c, float a)
    {
        c.a = a;
        return c;
    }

    // grafika i dźwięk generowane z kodu, żeby projekt nie potrzebował żadnych plików

    static Sprite MakeCircle(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - d)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    // Jedno uderzenie metronomu, plik trwa dokładnie jedną miarę i jest zapętlony.
    static AudioClip MakeClick()
    {
        const int rate = 44100;
        int length = Mathf.RoundToInt(Beat * rate);
        var data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)rate;
            data[i] = 0.5f * Mathf.Sin(2f * Mathf.PI * 1500f * t) * Mathf.Exp(-t * 60f);
        }
        var clip = AudioClip.Create("Click", length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
