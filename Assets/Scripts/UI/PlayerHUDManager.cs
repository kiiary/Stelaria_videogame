using System.Collections.Generic;
using UnityEngine;

public class PlayerHUDManager : MonoBehaviour
{
    public static PlayerHUDManager Instance { get; private set; }

    static readonly Color[] PlayerColors =
    {
        new Color(0.55f, 0.18f, 0.85f),  // P0 — Purple
        new Color(0.95f, 0.55f, 0.05f),  // P1 — Orange
        new Color(0.10f, 0.85f, 0.90f),  // P2 — Cyan
        new Color(0.95f, 0.55f, 0.05f),  // P3 — Orange
    };

    static readonly CornerAnchor[] Corners =
    {
        CornerAnchor.TopLeft,
        CornerAnchor.TopRight,
        CornerAnchor.BottomLeft,
        CornerAnchor.BottomRight,
    };

    PlayerHUDCorner[] _corners = new PlayerHUDCorner[4];

    void Awake()
    {
        Instance = this;
        gameObject.AddComponent<DiceSidePanel>();
    }

    void OnEnable()  => GameEvents.OnGameStarted += OnGameStarted;
    void OnDisable() => GameEvents.OnGameStarted -= OnGameStarted;

    void OnGameStarted(IReadOnlyList<Player> players)
    {
        for (int i = 0; i < Mathf.Min(players.Count, 4); i++)
        {
            var go            = new GameObject("HUDCorner_P" + i);
            go.transform.SetParent(transform);

            var corner        = go.AddComponent<PlayerHUDCorner>();
            corner.player      = players[i];
            corner.anchor      = Corners[i];
            corner.accentColor = PlayerColors[i];
            corner.maxStat     = 10;

            _corners[i] = corner;
        }
    }

    public PlayerHUDCorner GetCorner(int index) =>
        index >= 0 && index < _corners.Length ? _corners[index] : null;
}
