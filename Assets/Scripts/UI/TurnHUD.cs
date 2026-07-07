using UnityEngine;

public class TurnHUD : MonoBehaviour
{
    ParticleSystem _diceEffect;
    int   _lastRollId = -1;
    float _rollTime   = -999f;

    GUIStyle _panel, _roundLbl, _nameLbl, _statLbl, _diceNum, _diceLbl, _activeLbl;
    Texture2D _darkTex, _goldTex, _cyanTex;
    bool _ready;

    void Awake()
    {
        var go = GameObject.Find("DiceRollEffect");
        if (go != null) _diceEffect = go.GetComponent<ParticleSystem>();
    }

    void Update()
    {
        var tm = TurnManager.Instance;
        if (tm == null) return;
        if (tm.RollId != _lastRollId)
        {
            _lastRollId = tm.RollId;
            _rollTime   = Time.realtimeSinceStartup;
            _diceEffect?.Play();
        }
    }

    void Build()
    {
        if (_ready && _darkTex != null) return;
        _darkTex = Tex(new Color(0.03f, 0.05f, 0.16f, 0.92f));
        _goldTex = Tex(new Color(1f,    0.82f, 0.15f, 1f   ));
        _cyanTex = Tex(new Color(0.2f,  0.85f, 1f,    1f   ));

        _panel    = new GUIStyle { normal = { background = _darkTex } };
        _roundLbl = Lbl(24,  FontStyle.Bold,   new Color(1f,    0.82f, 0.15f), TextAnchor.MiddleCenter);
        _nameLbl  = Lbl(22,  FontStyle.Bold,   Color.white,                   TextAnchor.MiddleLeft);
        _statLbl  = Lbl(15,  FontStyle.Normal, new Color(0.65f, 0.92f, 1f),   TextAnchor.MiddleLeft);
        _diceNum  = Lbl(110, FontStyle.Bold,   new Color(0.2f,  0.88f, 1f),   TextAnchor.MiddleCenter);
        _diceLbl  = Lbl(18,  FontStyle.Bold,   new Color(1f,    0.82f, 0.15f),TextAnchor.MiddleCenter);
        _activeLbl= Lbl(13,  FontStyle.Bold,   new Color(0.3f,  1f,    0.5f), TextAnchor.MiddleLeft);
        _ready = true;
    }

    void OnGUI()
    {
        var tm = TurnManager.Instance;
        if (tm == null) return;
        Build();

        float sw = Screen.width, sh = Screen.height, p = 14f;
        var pl = tm.CurrentPlayer;

        // ── PLAYER CARD (left) ──────────────────────────────────
        float pw = 272f, ph = 172f;
        Panel(p, p, pw, ph);
        Strip(p, p,         pw, 4f, _goldTex);
        Strip(p, p + ph - 4f, pw, 4f, _goldTex);

        GUI.Label(R(p+10, p+8,   pw-20, 32), "▶ " + pl.characterName, _nameLbl);
        GUI.Label(R(p+10, p+46,  pw-20, 22), "HP   " + Dots(pl.stats.health, 10),        _statLbl);
        GUI.Label(R(p+10, p+68,  pw-20, 22), "INT  " + Dots(pl.stats.intelligence, 10),  _statLbl);
        GUI.Label(R(p+10, p+90,  pw-20, 22), "HUM  " + Dots(pl.stats.humanity, 10),      _statLbl);
        GUI.Label(R(p+10, p+118, pw-20, 22), "◆ Recursos: " + pl.resources,         _statLbl);
        GUI.Label(R(p+10, p+144, pw-20, 22), "✦ turno activo",                      _activeLbl);

        // ── ROUND BADGE (top center) ────────────────────────────
        float rw = 220f, rh = 48f, rx = (sw - rw) * .5f;
        Panel(rx, p, rw, rh);
        Strip(rx, p, rw, 4f, _cyanTex);
        GUI.Label(R(rx, p + 2f, rw, rh), "✦  RONDA  " + tm.CurrentRound + "  ✦", _roundLbl);

        // ── DICE PANEL (center) ─────────────────────────────────
        if (tm.LastRoll > 0)
        {
            float age   = Time.realtimeSinceStartup - _rollTime;
            float scale = Mathf.SmoothStep(0f, 1f, Mathf.Min(age * 6f, 1f));

            float dw = 200f, dh = 186f;
            float dx = (sw - dw) * .5f, dy = (sh - dh) * .5f + 28f;

            var prevMatrix = GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(scale, scale),
                                        new Vector2(dx + dw * .5f, dy + dh * .5f));

            Panel(dx, dy, dw, dh);
            Strip(dx, dy,           dw, 5f, _goldTex);
            Strip(dx, dy + dh - 5f, dw, 5f, _goldTex);
            GUI.Label(R(dx, dy + 8f,  dw, 28f),  "◈  DADO  ◈",         _diceLbl);
            GUI.Label(R(dx, dy + 30f, dw, 136f), tm.LastRoll.ToString(), _diceNum);

            GUI.matrix = prevMatrix;
        }
    }

    void Panel(float x, float y, float w, float h) => GUI.Box(R(x, y, w, h), GUIContent.none, _panel);
    void Strip(float x, float y, float w, float h, Texture2D t)
    {
        var c = GUI.color; GUI.color = Color.white;
        GUI.DrawTexture(R(x, y, w, h), t);
        GUI.color = c;
    }

    static string Dots(int v, int max)
    {
        int filled = Mathf.Clamp(v, 0, max);
        return new string('●', filled) + new string('○', Mathf.Max(0, max - filled)) + "  " + v;
    }

    static Rect     R(float x, float y, float w, float h) => new Rect(x, y, w, h);
    static Texture2D Tex(Color c) { var t = new Texture2D(2, 2); t.SetPixels(new[]{c,c,c,c}); t.Apply(); return t; }
    static GUIStyle Lbl(int sz, FontStyle fs, Color col, TextAnchor a) =>
        new GUIStyle(GUI.skin.label) { fontSize = sz, fontStyle = fs, alignment = a, normal = { textColor = col } };
}
