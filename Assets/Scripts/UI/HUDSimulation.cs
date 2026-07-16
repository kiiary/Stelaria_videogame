using System.Collections;
using UnityEngine;

// Simulates a full turn loop through the event bus so every UI panel gets
// exercised without needing the real TurnManager to run.
// Disable this component (or keep pauseLoop ON) when testing manually.
public class HUDSimulation : MonoBehaviour
{
    [Header("Velocidad")]
    [SerializeField] float stepDelay = 1.2f;   // between steps within a turn
    [SerializeField] float turnDelay = 0.6f;   // between turns

    int _turnIndex = 0;
    int _round     = 1;

    void Start() => StartCoroutine(SimLoop());

    IEnumerator SimLoop()
    {
        yield return new WaitForSeconds(2f); // let game and UI boot

        var gm = GameManager.Instance;
        if (gm == null || gm.TotalPlayers == 0) yield break;

        while (true)
        {
            yield return Pause(); // wait if paused before starting each turn

            var player = gm.GetPlayer(_turnIndex);
            if (player == null) { Advance(gm); continue; }

            // 1 — Activate
            GameEvents.FirePlayerActivated(player);
            yield return Pause(stepDelay);

            // 2 — Dice roll
            GameEvents.FireDiceRolled(Random.Range(1, 7), player);
            yield return Pause(stepDelay);

            // 3 — One game event (stat / resource)
            FireRandomEvent(player);
            yield return Pause(stepDelay);

            // 4 — Deactivate
            GameEvents.FirePlayerDeactivated(player);
            yield return Pause(turnDelay);

            // 5 — Advance turn
            var prev = player;
            Advance(gm);
            GameEvents.FireTurnChanged(gm.GetPlayer(_turnIndex), prev);

            // 6 — New round?
            if (_turnIndex == 0)
                GameEvents.FireRoundChanged(_round);
        }
    }

    // Waits `seconds`, but idles whenever TurnManager is present and enabled.
    // HUDSimulation only fires events when TurnManager component is disabled (pure demo mode).
    // To stop everything: keep TurnManager enabled and use pauseLoop.
    // To demo without TurnManager: disable the TurnManager component.
    IEnumerator Pause(float seconds = 0f)
    {
        float remaining = seconds;
        while (true)
        {
            bool tmPresent = TurnManager.Instance != null && TurnManager.Instance.enabled;
            if (tmPresent) { yield return null; continue; }
            if (remaining <= 0f) yield break;
            remaining -= Time.unscaledDeltaTime;
            yield return null;
        }
    }

    void Advance(GameManager gm)
    {
        _turnIndex = (_turnIndex + 1) % gm.TotalPlayers;
        if (_turnIndex == 0) _round++;
    }

    void FireRandomEvent(Player player)
    {
        int e = Random.Range(0, 10);
        if      (e < 4) player.ModifyStat(StatType.Health,      -Random.Range(1, 3));
        else if (e < 5) player.ModifyStat(StatType.Health,       1);
        else if (e < 7) player.ModifyStat(StatType.Intelligence, 1);
        else if (e < 8) player.ModifyStat(StatType.Humanity,    -1);
        else             player.ModifyResources(1);
    }

    [ContextMenu("Run Demo Burst")]
    void RunDemoBurst() => StartCoroutine(DemoBurst());

    IEnumerator DemoBurst()
    {
        Debug.Log("=== DEMO BURST INICIADO ===");
        var gm = GameManager.Instance;
        if (gm == null) yield break;

        for (int i = 0; i < gm.TotalPlayers * 2; i++)
        {
            yield return Pause(0.4f);
            var player = gm.GetPlayer(i % gm.TotalPlayers);
            if (player == null) continue;

            GameEvents.FirePlayerActivated(player);
            yield return Pause(0.3f);
            GameEvents.FireDiceRolled(Random.Range(1, 7), player);
            yield return Pause(0.3f);
            player.ModifyStat(StatType.Health, -2);
            yield return Pause(0.3f);
            GameEvents.FirePlayerDeactivated(player);
        }

        Debug.Log("=== DEMO BURST COMPLETADO ===");
    }
}
