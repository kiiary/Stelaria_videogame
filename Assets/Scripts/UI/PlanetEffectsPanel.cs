using UnityEngine;

public class PlanetEffectsPanel : MonoBehaviour
{
    public string PlanetName = "Thalassa";
    [TextArea(2, 4)]
    public string EffectText = "Los tripulantes no ganan ni Inteligencia\nni Humanidad en este planeta.";

    GUIStyle _panelStyle, _titleStyle, _planetStyle, _textStyle;
    Texture2D _darkTex;
    bool _ready;

    const float W = 340f, H = 112f;

    void Build()
    {
        if (_ready && _darkTex != null) return;
        _darkTex    = SolidTex(new Color(0.04f, 0.02f, 0.14f, 0.93f));
        _panelStyle = new GUIStyle { normal = { background = _darkTex } };
        _titleStyle = Lbl(12, FontStyle.Bold,          new Color(0.65f, 0.45f, 1.00f), TextAnchor.MiddleCenter);
        _planetStyle= Lbl(16, FontStyle.BoldAndItalic, new Color(0.90f, 0.75f, 1.00f), TextAnchor.MiddleCenter);
        _textStyle  = Lbl(11, FontStyle.Normal,        new Color(0.75f, 0.85f, 1.00f), TextAnchor.MiddleCenter);
        _textStyle.wordWrap = true;
        _ready = true;
    }

    void OnGUI()
    {
        Build();

        float sw = Screen.width, sh = Screen.height;
        float x = (sw - W) * 0.5f, y = sh - H - 14f;

        // Shadow
        Quad(x + 4f, y + 4f, W, H, new Color(0f, 0f, 0f, 0.60f));

        // Panel
        GUI.Box(R(x, y, W, H), GUIContent.none, _panelStyle);

        // Border (purple)
        Color border = new Color(0.55f, 0.20f, 0.90f, 0.90f);
        Quad(x,           y,           W,  2f, border);
        Quad(x,           y + H - 2f,  W,  2f, border);
        Quad(x,           y,           2f, H,  new Color(0.55f, 0.20f, 0.90f, 0.55f));
        Quad(x + W - 2f,  y,           2f, H,  new Color(0.55f, 0.20f, 0.90f, 0.55f));
        Quad(x, y, W, 4f, new Color(0.55f, 0.20f, 0.90f, 0.85f));

        // Content
        GUI.Label(R(x, y + 6f,   W, 20f),       "Efectos del planeta", _titleStyle);
        GUI.Label(R(x, y + 26f,  W, 24f),        PlanetName,            _planetStyle);
        GUI.Label(R(x + 8f, y + 50f, W - 16f, 56f), EffectText,        _textStyle);
    }

    static void Quad(float x, float y, float w, float h, Color c)
    {
        var p = GUI.color; GUI.color = c;
        GUI.DrawTexture(R(x, y, w, h), Texture2D.whiteTexture);
        GUI.color = p;
    }

    static Rect      R(float x, float y, float w, float h) => new Rect(x, y, w, h);
    static Texture2D SolidTex(Color c) { var t = new Texture2D(2, 2); t.SetPixels(new[]{c,c,c,c}); t.Apply(); return t; }
    static GUIStyle  Lbl(int sz, FontStyle fs, Color col, TextAnchor a) =>
        new GUIStyle(GUI.skin.label) { fontSize = sz, fontStyle = fs, normal = { textColor = col }, alignment = a };
}
