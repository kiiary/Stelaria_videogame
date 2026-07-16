using System.Collections.Generic;
using UnityEngine;

public enum CornerAnchor { TopLeft, TopRight, BottomLeft, BottomRight }

public class PlayerHUDCorner : MonoBehaviour
{
    public Player       player;
    public CornerAnchor anchor;
    public Color        accentColor = Color.white;
    public int          maxStat     = 10;

    Texture2D _portrait;
    bool      _isActive;

    int   _flashFrames = -1;
    Color _flashColor  = Color.red;
    int   _ambientTimer;

    struct HUDParticle { public Vector2 pos, vel; public float age, maxAge, size; public Color color; }
    readonly List<HUDParticle> _particles = new List<HUDParticle>(64);

    GUIStyle   _panelStyle, _nameStyle, _initialStyle, _valueStyle;
    GUIStyle[] _iconStyles;
    Texture2D  _darkTex, _discBgTex, _discRingTex, _pulseRingTex;
    bool _ready;

    const float W = 390f, H = 104f, PAD = 8f;
    const float DISC = 84f, IPAD = 10f;

    static readonly string[] Icons   = { "♥", "⊙", "◆", "✦" };
    static readonly Color[]  IColors = {
        new Color(1.00f, 0.28f, 0.28f),
        new Color(1.00f, 0.65f, 0.10f),
        new Color(0.20f, 0.85f, 0.95f),
        new Color(0.80f, 0.60f, 1.00f),
    };

    void Start()
    {
        if (player == null) return;
        _isActive = player.isActive;
        _portrait = Resources.Load<Texture2D>("Portraits/" + player.characterName.Replace(" ", "_"));
    }

    void OnEnable()
    {
        GameEvents.OnStatChanged       += OnStatChanged;
        GameEvents.OnResourcesChanged  += OnResourcesChanged;
        GameEvents.OnPlayerActivated   += OnPlayerActivated;
        GameEvents.OnPlayerDeactivated += OnPlayerDeactivated;
    }

    void OnDisable()
    {
        GameEvents.OnStatChanged       -= OnStatChanged;
        GameEvents.OnResourcesChanged  -= OnResourcesChanged;
        GameEvents.OnPlayerActivated   -= OnPlayerActivated;
        GameEvents.OnPlayerDeactivated -= OnPlayerDeactivated;
    }

    void OnStatChanged(Player p, StatType type, int oldVal, int newVal)
    {
        if (p != player) return;
        PanelPos(out float px, out float py);
        var origin = new Vector2(DiscCX(px), py + DISC * 0.5f);

        if (newVal == oldVal) return;
        bool gained = newVal > oldVal;

        if (type == StatType.Health)
        {
            if (gained)  { Flash(new Color(0.10f, 1f,    0.20f, 0.30f)); Burst(16, origin, new Color(0.20f, 1f,    0.30f), 50f, 100f, 3f, 7f, 0.5f, 1f); }
            else         { Flash(new Color(1f,    0.05f, 0.05f, 0.40f)); Burst(16, origin, new Color(1f,    0.15f, 0.15f), 50f, 100f, 3f, 7f, 0.5f, 1f); }
        }
        else if (type == StatType.Intelligence)
        {
            if (gained)  { Flash(new Color(1f,    0.65f, 0.10f, 0.30f)); Burst(16, origin, new Color(1f,    0.65f, 0.10f), 50f, 100f, 3f, 7f, 0.5f, 1f); }
            else         { Flash(new Color(0.40f, 0.20f, 0.02f, 0.40f)); Burst(16, origin, new Color(0.45f, 0.22f, 0.03f), 50f, 100f, 3f, 7f, 0.5f, 1f); }
        }
        else if (type == StatType.Humanity)
        {
            if (gained)  { Flash(new Color(0.20f, 0.85f, 0.95f, 0.30f)); Burst(16, origin, new Color(0.20f, 0.85f, 0.95f), 50f, 100f, 3f, 7f, 0.5f, 1f); }
            else         { Flash(new Color(0.04f, 0.20f, 0.28f, 0.45f)); Burst(16, origin, new Color(0.05f, 0.22f, 0.32f), 50f, 100f, 3f, 7f, 0.5f, 1f); }
        }
    }

    void OnResourcesChanged(Player p, int oldVal, int newVal)
    {
        if (p != player) return;
        PanelPos(out float px, out float py);
        var origin = new Vector2(DiscCX(px), py + DISC * 0.5f);

        if (newVal > oldVal)
        {
            Flash(new Color(0.15f, 0.50f, 1f, 0.30f));
            Burst(16, origin, new Color(0.25f, 0.65f, 1f), 50f, 100f, 3f, 7f, 0.5f, 1f);
        }
        else if (newVal < oldVal)
        {
            Flash(new Color(0.08f, 0.05f, 0.12f, 0.50f));
            Burst(16, origin, new Color(0.18f, 0.12f, 0.22f), 50f, 100f, 3f, 7f, 0.5f, 1f);
        }
    }

    void Flash(Color col) { _flashColor = col; _flashFrames = 0; }

    void OnPlayerActivated(Player p)
    {
        if (p != player) return;
        _isActive = true;
    }

    void OnPlayerDeactivated(Player p)
    {
        if (p != player) return;
        _isActive     = false;
        _ambientTimer = 0;
    }

    void Update()
    {
        if (player == null) return;

        if (_flashFrames >= 0) _flashFrames++;

        if (_isActive)
        {
            _ambientTimer++;
            if (_ambientTimer >= 40)
            {
                _ambientTimer = 0;
                PanelPos(out float px, out float py);
                bool onRight = anchor == CornerAnchor.TopRight || anchor == CornerAnchor.BottomRight;
                float ex = onRight
                    ? Random.Range(px + 8f, px + W - DISC - IPAD * 2)
                    : Random.Range(px + DISC + IPAD * 2, px + W - 8f);
                _particles.Add(new HUDParticle
                {
                    pos    = new Vector2(ex, py + 4f),
                    vel    = new Vector2(Random.Range(-4f, 4f), Random.Range(-26f, -12f)),
                    age    = 0f, maxAge = Random.Range(1.5f, 2.8f),
                    size   = Random.Range(2f, 4.5f), color = accentColor
                });
            }
        }
        else _ambientTimer = 0;

        float dt = Time.unscaledDeltaTime;
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.age += dt; p.pos += p.vel * dt; p.vel *= Mathf.Max(0f, 1f - dt * 4f);
            _particles[i] = p;
            if (p.age >= p.maxAge) _particles.RemoveAt(i);
        }
    }

    void Build()
    {
        if (_ready && _darkTex != null) return;

        _darkTex      = SolidTex(new Color(0.04f, 0.02f, 0.14f, 0.93f));
        _discBgTex    = MakeDisc(80, new Color(accentColor.r * 0.22f, accentColor.g * 0.22f, accentColor.b * 0.22f, 0.95f));
        _discRingTex  = MakeRing(80, 0.75f, new Color(accentColor.r, accentColor.g, accentColor.b, 1f));
        _pulseRingTex = MakeRing(80, 0.62f, new Color(accentColor.r, accentColor.g, accentColor.b, 0.6f));

        _panelStyle   = new GUIStyle { normal = { background = _darkTex } };
        _nameStyle    = Lbl(17, FontStyle.Bold,
                             Color.white, TextAnchor.MiddleLeft);
        _initialStyle = Lbl(30, FontStyle.Bold,
                             new Color(accentColor.r, accentColor.g, accentColor.b, 0.85f),
                             TextAnchor.MiddleCenter);
        _valueStyle   = Lbl(19, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);

        _iconStyles = new GUIStyle[4];
        for (int i = 0; i < 4; i++)
            _iconStyles[i] = Lbl(21, FontStyle.Normal, IColors[i], TextAnchor.MiddleCenter);

        _ready = true;
    }

    void OnGUI()
    {
        if (player == null) return;
        Build();

        PanelPos(out float x, out float y);
        bool onRight = anchor == CornerAnchor.TopRight || anchor == CornerAnchor.BottomRight;

        Quad(x + 4f, y + 4f, W, H, new Color(0f, 0f, 0f, 0.55f));
        GUI.Box(R(x, y, W, H), GUIContent.none, _panelStyle);

        Quad(x,           y,           W,  2f, new Color(accentColor.r, accentColor.g, accentColor.b, 0.55f));
        Quad(x,           y + H - 2f,  W,  2f, new Color(accentColor.r, accentColor.g, accentColor.b, 0.55f));
        Quad(x,           y,           2f, H,  new Color(accentColor.r, accentColor.g, accentColor.b, 0.40f));
        Quad(x + W - 2f,  y,           2f, H,  new Color(accentColor.r, accentColor.g, accentColor.b, 0.40f));

        Quad(x, y,           W, 4f, new Color(accentColor.r, accentColor.g, accentColor.b, 0.90f));
        Quad(x, y + H - 4f,  W, 4f, new Color(accentColor.r, accentColor.g, accentColor.b, 0.55f));

        // Event flash overlay
        if (_flashFrames >= 0 && _flashFrames < 28)
        {
            var prev = GUI.color;
            float t = 1f - _flashFrames / 28f;
            GUI.color = new Color(_flashColor.r, _flashColor.g, _flashColor.b, _flashColor.a * t);
            GUI.DrawTexture(R(x, y, W, H), Texture2D.whiteTexture);
            GUI.color = prev;
        }

        float discX = onRight ? x + W - DISC - IPAD : x + IPAD;
        float discY = y + (H - DISC) * 0.5f;
        DrawDisc(discX, discY);

        // Active pulse ring around disc
        if (_isActive)
        {
            float pulse = (Mathf.Sin(Time.unscaledTime * 5f) + 1f) * 0.5f;
            var prev = GUI.color;
            GUI.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.22f + pulse * 0.35f);
            GUI.DrawTexture(R(discX - 7f, discY - 7f, DISC + 14f, DISC + 14f), _pulseRingTex);
            GUI.color = prev;
        }

        float nameX = onRight ? x + 8f : x + DISC + IPAD * 2f;
        float nameW = W - DISC - IPAD * 3f;
        string prefix = _isActive ? "★ " : "◇ ";
        GUI.Label(R(nameX, y - 26f, nameW, 24f), prefix + player.characterName, _nameStyle);

        DrawStats(nameX, y + 8f, nameW);
        DrawParticles();
    }

    void DrawDisc(float dx, float dy)
    {
        GUI.DrawTexture(R(dx, dy, DISC, DISC), _discBgTex);

        if (_portrait != null)
            GUI.DrawTexture(R(dx + 6f, dy + 6f, DISC - 12f, DISC - 12f), _portrait, ScaleMode.ScaleAndCrop);
        else
            GUI.Label(R(dx, dy, DISC, DISC), Initials(player.characterName), _initialStyle);

        var prev = GUI.color;
        GUI.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.95f);
        GUI.DrawTexture(R(dx, dy, DISC, DISC), _discRingTex);
        GUI.color = prev;
    }

    void DrawStats(float sx, float sy, float sw)
    {
        int[] vals = {
            player.stats.health,
            player.stats.intelligence,
            player.stats.humanity,
            player.resources
        };
        float colW = sw / 4f;
        for (int i = 0; i < 4; i++)
        {
            float cx = sx + i * colW;
            GUI.Label(R(cx, sy,        colW, 36f), Icons[i],            _iconStyles[i]);
            GUI.Label(R(cx, sy + 36f,  colW, 28f), vals[i].ToString(),  _valueStyle);
        }
    }

    void DrawParticles()
    {
        if (_particles.Count == 0) return;
        var prev = GUI.color;
        foreach (var p in _particles)
        {
            float a = Mathf.SmoothStep(1f, 0f, p.age / p.maxAge);
            GUI.color = new Color(p.color.r, p.color.g, p.color.b, a);
            GUI.DrawTexture(R(p.pos.x - p.size * 0.5f, p.pos.y - p.size * 0.5f, p.size, p.size), Texture2D.whiteTexture);
        }
        GUI.color = prev;
    }

    void Burst(int n, Vector2 o, Color col, float mn, float mx, float ms, float mxs, float ml, float mxl)
    {
        for (int i = 0; i < n; i++)
        {
            float a = Random.Range(0f, Mathf.PI * 2f), s = Random.Range(mn, mx);
            _particles.Add(new HUDParticle
            {
                pos    = o + new Vector2(Random.Range(-5f, 5f), Random.Range(-4f, 4f)),
                vel    = new Vector2(Mathf.Cos(a) * s, Mathf.Sin(a) * s),
                age    = 0f, maxAge = Random.Range(ml, mxl),
                size   = Random.Range(ms, mxs), color = col
            });
        }
    }

    void PanelPos(out float x, out float y)
    {
        x = (anchor == CornerAnchor.TopRight || anchor == CornerAnchor.BottomRight)
            ? Screen.width  - W - PAD : PAD;
        y = (anchor == CornerAnchor.BottomLeft || anchor == CornerAnchor.BottomRight)
            ? Screen.height - H - PAD : PAD + 28f;
    }

    float DiscCX(float panelX)
    {
        bool r = anchor == CornerAnchor.TopRight || anchor == CornerAnchor.BottomRight;
        return panelX + (r ? W - DISC * 0.5f - IPAD : DISC * 0.5f + IPAD);
    }

    static string Initials(string name)
    {
        var parts = name.Split(' ');
        if (parts.Length >= 2) return "" + parts[0][0] + parts[1][0];
        return name.Length > 0 ? name[0].ToString() : "?";
    }

    static void      Quad(float x, float y, float w, float h, Color c) { var p = GUI.color; GUI.color = c; GUI.DrawTexture(R(x, y, w, h), Texture2D.whiteTexture); GUI.color = p; }
    static Rect      R(float x, float y, float w, float h) => new Rect(x, y, w, h);
    static Texture2D SolidTex(Color c) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.SetPixels(new[]{c,c,c,c}); t.Apply(); return t; }

    static Texture2D MakeDisc(int size, Color col)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float cx = (size - 1) * 0.5f, cy = (size - 1) * 0.5f, r = size * 0.5f - 0.5f;
        for (int yy = 0; yy < size; yy++)
        for (int xx = 0; xx < size; xx++)
        {
            float d = Mathf.Sqrt((xx - cx) * (xx - cx) + (yy - cy) * (yy - cy));
            t.SetPixel(xx, yy, d <= r ? col : Color.clear);
        }
        t.Apply(); return t;
    }

    static Texture2D MakeRing(int size, float innerFrac, Color col)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float cx = (size - 1) * 0.5f, cy = (size - 1) * 0.5f;
        float r = size * 0.5f - 0.5f, ir = r * innerFrac;
        for (int yy = 0; yy < size; yy++)
        for (int xx = 0; xx < size; xx++)
        {
            float d = Mathf.Sqrt((xx - cx) * (xx - cx) + (yy - cy) * (yy - cy));
            t.SetPixel(xx, yy, (d <= r && d >= ir) ? col : Color.clear);
        }
        t.Apply(); return t;
    }

    static GUIStyle Lbl(int sz, FontStyle fs, Color col, TextAnchor a) =>
        new GUIStyle(GUI.skin.label) { fontSize = sz, fontStyle = fs, normal = { textColor = col }, alignment = a };
}
