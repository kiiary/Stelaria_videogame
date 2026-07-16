using UnityEngine;

// Attach to any GameObject.
// Use the Inspector buttons (custom editor) OR right-click this component header
// to fire individual events and test how the UI reacts — no code required.
public class EventTester : MonoBehaviour
{
    [Header("Dado")]
    public int rollValue = 4;

    [Header("Jugador")]
    public int      playerIndex   = 0;
    public StatType statType      = StatType.Health;
    public int      statDelta     = -10;
    public int      resourceDelta = -5;

    [Header("Turno")]
    public int roundNumber = 2;

    // ── Public so the custom Editor can call them with buttons ──

    [ContextMenu("Fire / Dice Rolled")]
    public void FireDiceRolled()
    {
        var p = GetPlayer();
        if (p != null) GameEvents.FireDiceRolled(rollValue, p);
    }

    [ContextMenu("Fire / Turn Changed")]
    public void FireTurnChanged()
    {
        if (GameManager.Instance == null) return;
        var next = GameManager.Instance.GetPlayer(playerIndex);
        var prev = GameManager.Instance.GetPlayer((playerIndex + 1) % GameManager.Instance.TotalPlayers);
        if (next != null) GameEvents.FireTurnChanged(next, prev);
    }

    [ContextMenu("Fire / Stat Changed")]
    public void FireStatChanged()
    {
        var p = GetPlayer();
        if (p != null) p.ModifyStat(statType, statDelta);
    }

    [ContextMenu("Fire / Resources Changed")]
    public void FireResourcesChanged()
    {
        var p = GetPlayer();
        if (p != null) p.ModifyResources(resourceDelta);
    }

    [ContextMenu("Fire / Player Activated")]
    public void FirePlayerActivated()
    {
        var p = GetPlayer();
        if (p != null) GameEvents.FirePlayerActivated(p);
    }

    [ContextMenu("Fire / Player Deactivated")]
    public void FirePlayerDeactivated()
    {
        var p = GetPlayer();
        if (p != null) GameEvents.FirePlayerDeactivated(p);
    }

    [ContextMenu("Fire / Round Changed")]
    public void FireRoundChanged()
    {
        GameEvents.FireRoundChanged(roundNumber);
    }

    [ContextMenu("Fire / Turn Order Reversed")]
    public void FireTurnOrderReversed()
    {
        if (TurnManager.Instance != null) TurnManager.Instance.ReverseOrder();
    }

    // ────────────────────────────────────────────────────────────

    Player GetPlayer()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("EventTester: GameManager no encontrado. ¿Está el juego corriendo?");
            return null;
        }
        var p = GameManager.Instance.GetPlayer(playerIndex);
        if (p == null)
            Debug.LogWarning("EventTester: jugador " + playerIndex + " no encontrado.");
        return p;
    }
}
