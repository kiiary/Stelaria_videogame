using UnityEngine;

public class BoardFrame : MonoBehaviour
{
    GUIStyle _mapLabelStyle, _chevronStyle;
    bool _ready;

    // Inset from screen edges to avoid overlapping player corners
    const float MX = 415f;  // horizontal margin (player corner W=390 + PAD)
    const float MY = 148f;  // vertical margin (player corner H=104 + PAD + name)

    void Build()
    {
        if (_ready) return;
        _mapLabelStyle = Lbl(12, FontStyle.Normal, new Color(0.75f, 0.55f, 1.00f, 0.85f), TextAnchor.MiddleCenter);
        _chevronStyle  = Lbl(14, FontStyle.Bold,   new Color(0.50f, 0.18f, 0.85f, 0.65f), TextAnchor.MiddleLeft);
        _ready = true;
    }

    void OnGUI()
    {
        Build();

        float sw = Screen.width, sh = Screen.height;
        float fx = MX, fy = MY, fw = sw - MX * 2f, fh = sh - MY * 2f;

        Color lineCol   = new Color(0.50f, 0.18f, 0.85f, 0.38f);
        Color bracketCol= new Color(0.55f, 0.20f, 0.90f, 0.75f);
        const float LW  = 2f, BL = 34f;  // line width, bracket leg length

        // Frame border lines
        Quad(fx,        fy,      fw, LW, lineCol);
        Quad(fx,        fy + fh, fw, LW, lineCol);
        Quad(fx,        fy,      LW, fh, lineCol);
        Quad(fx + fw,   fy,      LW, fh, lineCol);

        // Corner brackets — each corner gets two thick L-legs
        // Top-left
        Quad(fx,         fy,       BL, LW * 2, bracketCol);
        Quad(fx,         fy,       LW * 2, BL, bracketCol);
        // Top-right
        Quad(fx + fw - BL, fy,    BL, LW * 2, bracketCol);
        Quad(fx + fw,      fy,    LW * 2, BL, bracketCol);
        // Bottom-left
        Quad(fx,         fy + fh - LW * 2, BL, LW * 2, bracketCol);
        Quad(fx,         fy + fh - BL,     LW * 2, BL, bracketCol);
        // Bottom-right
        Quad(fx + fw - BL, fy + fh - LW * 2, BL, LW * 2, bracketCol);
        Quad(fx + fw,      fy + fh - BL,     LW * 2, BL, bracketCol);

        // Chevrons on left and right sides (decorative)
        float cvY = fy + (fh - 56f) * 0.5f;
        GUI.Label(R(fx - 20f,    cvY, 18f, 56f), ">\n>\n>", _chevronStyle);
        GUI.Label(R(fx + fw + 4f, cvY, 18f, 56f), ">\n>\n>", _chevronStyle);

        // "Stelaria's Map" label at top of frame
        GUI.Label(R((sw - 200f) * 0.5f, fy + 8f, 200f, 20f), "Stelaria's Map", _mapLabelStyle);
    }

    static void Quad(float x, float y, float w, float h, Color c)
    {
        var p = GUI.color; GUI.color = c;
        GUI.DrawTexture(R(x, y, w, h), Texture2D.whiteTexture);
        GUI.color = p;
    }

    static Rect     R(float x, float y, float w, float h) => new Rect(x, y, w, h);
    static GUIStyle Lbl(int sz, FontStyle fs, Color col, TextAnchor a) =>
        new GUIStyle(GUI.skin.label) { fontSize = sz, fontStyle = fs, normal = { textColor = col }, alignment = a };
}
