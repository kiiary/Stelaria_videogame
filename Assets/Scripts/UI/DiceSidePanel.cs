using UnityEngine;

// Compact dice panel that sits flush against the active player's corner.
// Lifecycle: appears (anticipating) on PlayerActivated, locks on DiceRolled,
// disappears on PlayerDeactivated.
public class DiceSidePanel : MonoBehaviour
{
    Player _activePlayer;   // null = panel hidden
    Player _rollOwner;
    int    _confirmedRoll;

    bool _anticipating;
    int  _anticipateNum;
    int  _anticipateFrame;

    GUIStyle  _panelStyle, _titleLbl, _numConfirmed, _numAnticipate, _nameLbl;
    Texture2D _darkTex;
    bool      _ready;

    const float W             = 130f, H  = 104f;
    const float PAD           = 8f;
    const float CORNER_W      = 390f, CORNER_H = 104f, CORNER_Y_OFFSET = 28f;

    void OnEnable()
    {
        GameEvents.OnPlayerActivated   += OnPlayerActivated;
        GameEvents.OnPlayerDeactivated += OnPlayerDeactivated;
        GameEvents.OnDiceRolled        += OnDiceRolled;
    }

    void OnDisable()
    {
        GameEvents.OnPlayerActivated   -= OnPlayerActivated;
        GameEvents.OnPlayerDeactivated -= OnPlayerDeactivated;
        GameEvents.OnDiceRolled        -= OnDiceRolled;
    }

    void OnPlayerActivated(Player p)
    {
        _activePlayer    = p;
        _confirmedRoll   = 0;
        _rollOwner       = null;
        _anticipating    = true;
        _anticipateNum   = Random.Range(1, 7);
        _anticipateFrame = 0;
    }

    void OnPlayerDeactivated(Player p)
    {
        if (p == _activePlayer || p == _rollOwner)
        {
            _activePlayer  = null;
            _rollOwner     = null;
            _confirmedRoll = 0;
            _anticipating  = false;
        }
    }

    void OnDiceRolled(int value, Player roller)
    {
        _confirmedRoll = value;
        _rollOwner     = roller;
        _anticipating  = false;
    }

    void Update()
    {
        if (_anticipating)
        {
            _anticipateFrame++;
            if (_anticipateFrame % 3 == 0)
                _anticipateNum = Random.Range(1, 7);
        }
    }

    void Build()
    {
        if (_ready && _darkTex != null) return;
        _darkTex       = SolidTex(new Color(0.04f, 0.02f, 0.14f, 0.93f));
        _panelStyle    = new GUIStyle { normal = { background = _darkTex } };
        _titleLbl      = Lbl(11, FontStyle.Bold,   new Color(0.70f, 0.50f, 1.00f), TextAnchor.MiddleCenter);
        _numConfirmed  = Lbl(52, FontStyle.Bold,   Color.white,                     TextAnchor.MiddleCenter);
        _numAnticipate = Lbl(46, FontStyle.Bold,   Color.white,                     TextAnchor.MiddleCenter);
        _nameLbl       = Lbl(11, FontStyle.Normal, new Color(0.70f, 0.85f, 1.00f), TextAnchor.MiddleCenter);
        _ready = true;
    }

    void OnGUI()
    {
        // Use activePlayer while anticipating; rollOwner once confirmed.
        var pl = _anticipating ? _activePlayer : _rollOwner;
        if (pl == null) return;
        if (_confirmedRoll == 0 && !_anticipating) return;

        Build();

        Color accent = AccentOf(pl);
        GetPos(pl, out float x, out float y);

        float ba        = _anticipating ? 0.40f : 0.90f;
        Color borderCol = new Color(accent.r, accent.g, accent.b, ba);

        Quad(x + 4f, y + 4f, W, H, new Color(0f, 0f, 0f, 0.55f));
        GUI.Box(R(x, y, W, H), GUIContent.none, _panelStyle);

        Quad(x,          y,          W,  2f, borderCol);
        Quad(x,          y + H - 2f, W,  2f, borderCol);
        Quad(x,          y,          2f, H,  new Color(accent.r, accent.g, accent.b, ba * 0.6f));
        Quad(x + W - 2f, y,          2f, H,  new Color(accent.r, accent.g, accent.b, ba * 0.6f));

        Quad(x, y,          W, 4f, new Color(accent.r, accent.g, accent.b, ba));
        Quad(x, y + H - 4f, W, 4f, new Color(accent.r, accent.g, accent.b, ba * 0.55f));

        var prev = GUI.color;

        if (_anticipating)
            GUI.color = new Color(accent.r, accent.g, accent.b, 0.45f);
        else
        {
            float pulse = (Mathf.Sin(Time.unscaledTime * 4f) + 1f) * 0.5f;
            GUI.color = new Color(accent.r, accent.g, accent.b, 0.65f + pulse * 0.35f);
        }
        GUI.Label(R(x, y + 5f, W, 18f), "◈  DADO  ◈", _titleLbl);
        GUI.color = prev;

        if (_anticipating)
        {
            float flicker = (Mathf.Sin(Time.unscaledTime * 28f) + 1f) * 0.5f;
            GUI.color = new Color(1f, 1f, 1f, 0.25f + flicker * 0.35f);
            GUI.Label(R(x, y + 18f, W, 62f), _anticipateNum.ToString(), _numAnticipate);
        }
        else
        {
            GUI.Label(R(x, y + 18f, W, 62f), _confirmedRoll.ToString(), _numConfirmed);
        }
        GUI.color = prev;

        GUI.Label(R(x, y + H - 20f, W, 18f), pl.characterName, _nameLbl);
    }

    void GetPos(Player pl, out float x, out float y)
    {
        CornerAnchor anchor = CornerAnchor.TopLeft;
        var mgr = PlayerHUDManager.Instance;
        if (mgr != null)
            for (int i = 0; i < 4; i++)
            {
                var c = mgr.GetCorner(i);
                if (c != null && c.player == pl) { anchor = c.anchor; break; }
            }

        bool onRight  = anchor == CornerAnchor.TopRight  || anchor == CornerAnchor.BottomRight;
        bool onBottom = anchor == CornerAnchor.BottomLeft || anchor == CornerAnchor.BottomRight;

        x = onRight
            ? Screen.width - CORNER_W - PAD - W - PAD
            : CORNER_W + PAD + PAD;

        y = onBottom
            ? Screen.height - CORNER_H - PAD
            : PAD + CORNER_Y_OFFSET;
    }

    static Color AccentOf(Player pl)
    {
        var mgr = PlayerHUDManager.Instance;
        if (mgr == null) return Color.white;
        for (int i = 0; i < 4; i++)
        {
            var c = mgr.GetCorner(i);
            if (c != null && c.player == pl) return c.accentColor;
        }
        return Color.white;
    }

    static void      Quad(float x, float y, float w, float h, Color col) { var p = GUI.color; GUI.color = col; GUI.DrawTexture(R(x, y, w, h), Texture2D.whiteTexture); GUI.color = p; }
    static Rect      R(float x, float y, float w, float h) => new Rect(x, y, w, h);
    static Texture2D SolidTex(Color c) { var t = new Texture2D(2, 2); t.SetPixels(new[]{c,c,c,c}); t.Apply(); return t; }
    static GUIStyle  Lbl(int sz, FontStyle fs, Color col, TextAnchor a) =>
        new GUIStyle(GUI.skin.label) { fontSize = sz, fontStyle = fs, alignment = a, normal = { textColor = col } };
}
