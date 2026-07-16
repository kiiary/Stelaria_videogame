using UnityEngine;

public class TurnHUD : MonoBehaviour
{
    ParticleSystem _diceEffect;
    float          _rollTime    = -999f;
    int            _currentRound = 1;
    int            _lastRoll     = 0;

    GUIStyle  _panelStyle, _diceStyle, _turnTitleLbl, _turnNumLbl, _diceNum, _diceLbl;
    Texture2D _darkTex;
    bool      _ready;

    void Awake()
    {
        var go = GameObject.Find("DiceRollEffect");
        if (go != null) _diceEffect = go.GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        GameEvents.OnDiceRolled  += OnDiceRolled;
        GameEvents.OnRoundChanged += OnRoundChanged;
    }

    void OnDisable()
    {
        GameEvents.OnDiceRolled  -= OnDiceRolled;
        GameEvents.OnRoundChanged -= OnRoundChanged;
    }

    void OnRoundChanged(int round)
    {
        _currentRound = round;
    }

    void OnDiceRolled(int value, Player roller)
    {
        _lastRoll = value;
        _rollTime = Time.realtimeSinceStartup;
        if (PlayerHUDManager.Instance == null)
            _diceEffect?.Play();
    }

    void Build()
    {
        if (_ready && _darkTex != null) return;
        _darkTex      = SolidTex(new Color(0.04f, 0.02f, 0.14f, 0.95f));
        _panelStyle   = new GUIStyle { normal = { background = _darkTex } };
        _diceStyle    = new GUIStyle { normal = { background = _darkTex } };
        _turnTitleLbl = Lbl(13,  FontStyle.Bold,  new Color(0.70f, 0.50f, 1.00f), TextAnchor.MiddleCenter);
        _turnNumLbl   = Lbl(40,  FontStyle.Bold,  Color.white,                     TextAnchor.MiddleCenter);
        _diceNum      = Lbl(110, FontStyle.Bold,  new Color(0.20f, 0.88f, 1.00f), TextAnchor.MiddleCenter);
        _diceLbl      = Lbl(18,  FontStyle.Bold,  new Color(1.00f, 0.82f, 0.15f), TextAnchor.MiddleCenter);
        _ready = true;
    }

    void OnGUI()
    {
        Build();

        float sw = Screen.width, sh = Screen.height;

        // ── TURNO badge (top center) — driven by OnRoundChanged event ──
        float bw = 164f, bh = 74f;
        float bx = (sw - bw) * 0.5f, by = 8f;

        Quad(bx + 4f, by + 4f, bw, bh, new Color(0f, 0f, 0f, 0.65f));
        GUI.Box(R(bx, by, bw, bh), GUIContent.none, _panelStyle);

        Color border = new Color(0.55f, 0.20f, 0.90f, 1f);
        Quad(bx,           by,           bw,  2f, border);
        Quad(bx,           by + bh - 2f, bw,  2f, border);
        Quad(bx,           by,           2f,  bh, border);
        Quad(bx + bw - 2f, by,           2f,  bh, border);

        Quad(bx, by,           bw, 5f, new Color(0.55f, 0.20f, 0.90f, 0.90f));
        Quad(bx, by + bh - 4f, bw, 4f, new Color(0.30f, 0.10f, 0.60f, 0.80f));

        GUI.Label(R(bx, by + 6f,  bw, 22f), "TURNO",                    _turnTitleLbl);
        GUI.Label(R(bx, by + 24f, bw, 46f), _currentRound.ToString(),   _turnNumLbl);

        // ── DICE PANEL (center) — only shown when corner HUD is absent ──
        if (_lastRoll > 0 && PlayerHUDManager.Instance == null)
        {
            float age   = Time.realtimeSinceStartup - _rollTime;
            float scale = Mathf.SmoothStep(0f, 1f, Mathf.Min(age * 6f, 1f));

            float dw = 200f, dh = 186f;
            float dx = (sw - dw) * 0.5f, dy = (sh - dh) * 0.5f + 28f;

            var prevMatrix = GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(scale, scale), new Vector2(dx + dw * 0.5f, dy + dh * 0.5f));

            GUI.Box(R(dx, dy, dw, dh), GUIContent.none, _diceStyle);
            Quad(dx, dy,           dw, 5f, new Color(1f, 0.82f, 0.15f, 1f));
            Quad(dx, dy + dh - 5f, dw, 5f, new Color(1f, 0.82f, 0.15f, 1f));
            GUI.Label(R(dx, dy + 8f,  dw, 28f),  "◈  DADO  ◈",       _diceLbl);
            GUI.Label(R(dx, dy + 30f, dw, 136f), _lastRoll.ToString(), _diceNum);

            GUI.matrix = prevMatrix;
        }
    }

    static void      Quad(float x, float y, float w, float h, Color c) { var p = GUI.color; GUI.color = c; GUI.DrawTexture(R(x, y, w, h), Texture2D.whiteTexture); GUI.color = p; }
    static Rect      R(float x, float y, float w, float h) => new Rect(x, y, w, h);
    static Texture2D SolidTex(Color c) { var t = new Texture2D(2, 2); t.SetPixels(new[]{c,c,c,c}); t.Apply(); return t; }
    static GUIStyle  Lbl(int sz, FontStyle fs, Color col, TextAnchor a) =>
        new GUIStyle(GUI.skin.label) { fontSize = sz, fontStyle = fs, normal = { textColor = col }, alignment = a };
}
