using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EventTester))]
public class EventTesterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var tester = (EventTester)target;

        GUILayout.Space(10);
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        // ── Pause toggle (only useful in play mode) ──
        if (Application.isPlaying && TurnManager.Instance != null)
        {
            bool paused = TurnManager.Instance.pauseLoop;
            GUI.backgroundColor = paused ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.55f, 0.2f);
            string pauseLabel = paused
                ? "▐▐  PAUSADO  —  click para reanudar"
                : "▶  CORRIENDO  —  click para pausar";
            if (GUILayout.Button(pauseLabel, GUILayout.Height(30)))
                TurnManager.Instance.pauseLoop = !TurnManager.Instance.pauseLoop;
            GUI.backgroundColor = Color.white;
            GUILayout.Space(6);
        }
        else if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Entrá a Play Mode y activá Pause Loop en TurnManager para testear.", MessageType.Info);
            GUILayout.Space(4);
        }

        bool canFire = Application.isPlaying;

        // ── TURNO ──
        GUILayout.Label("TURNO", EditorStyles.boldLabel);

        GUI.enabled = canFire;

        GUI.backgroundColor = new Color(0.35f, 0.85f, 0.45f);
        if (GUILayout.Button("▶  Player Activated", GUILayout.Height(26)))
            tester.FirePlayerActivated();

        GUI.backgroundColor = new Color(0.85f, 0.35f, 0.35f);
        if (GUILayout.Button("■  Player Deactivated", GUILayout.Height(26)))
            tester.FirePlayerDeactivated();

        GUI.backgroundColor = new Color(0.35f, 0.6f, 1f);
        if (GUILayout.Button("→  Turn Changed", GUILayout.Height(26)))
            tester.FireTurnChanged();

        GUI.backgroundColor = new Color(0.85f, 0.85f, 0.35f);
        if (GUILayout.Button("↑  Round Changed", GUILayout.Height(26)))
            tester.FireRoundChanged();

        GUI.backgroundColor = new Color(0.7f, 0.4f, 0.95f);
        if (GUILayout.Button("⇄  Turn Order Reversed", GUILayout.Height(26)))
            tester.FireTurnOrderReversed();

        GUI.backgroundColor = Color.white;
        GUILayout.Space(6);

        // ── DADO ──
        GUILayout.Label("DADO", EditorStyles.boldLabel);

        GUI.backgroundColor = new Color(1f, 0.85f, 0.2f);
        if (GUILayout.Button("● Dice Rolled  (valor: " + tester.rollValue + ")", GUILayout.Height(26)))
            tester.FireDiceRolled();

        GUI.backgroundColor = Color.white;
        GUILayout.Space(6);

        // ── STATS ──
        GUILayout.Label("STATS", EditorStyles.boldLabel);

        GUI.backgroundColor = new Color(1f, 0.5f, 0.25f);
        if (GUILayout.Button("💥  Stat Changed  (" + tester.statType + " " + (tester.statDelta >= 0 ? "+" : "") + tester.statDelta + ")", GUILayout.Height(26)))
            tester.FireStatChanged();

        GUI.backgroundColor = new Color(0.45f, 0.9f, 0.55f);
        if (GUILayout.Button("◆  Resources Changed  (" + (tester.resourceDelta >= 0 ? "+" : "") + tester.resourceDelta + ")", GUILayout.Height(26)))
            tester.FireResourcesChanged();

        GUI.backgroundColor = Color.white;
        GUI.enabled = true;

        // ── Repaint so button labels update when fields change ──
        if (GUI.changed)
            Repaint();
    }
}
