using UnityEngine;

// Attach to any GameObject to log every GameEvent to the Unity console.
// Useful for verifying the event sequence when testing with EventTester.
// Disable this component to silence the logs when not needed.
public class GameEventLogger : MonoBehaviour
{
    void OnEnable()
    {
        GameEvents.OnGameStarted       += OnGameStarted;
        GameEvents.OnTurnChanged       += OnTurnChanged;
        GameEvents.OnRoundChanged      += OnRoundChanged;
        GameEvents.OnTurnOrderReversed += OnTurnOrderReversed;
        GameEvents.OnDiceRolled        += OnDiceRolled;
        GameEvents.OnStatChanged       += OnStatChanged;
        GameEvents.OnResourcesChanged  += OnResourcesChanged;
        GameEvents.OnPlayerActivated   += OnPlayerActivated;
        GameEvents.OnPlayerDeactivated += OnPlayerDeactivated;
    }

    void OnDisable()
    {
        GameEvents.OnGameStarted       -= OnGameStarted;
        GameEvents.OnTurnChanged       -= OnTurnChanged;
        GameEvents.OnRoundChanged      -= OnRoundChanged;
        GameEvents.OnTurnOrderReversed -= OnTurnOrderReversed;
        GameEvents.OnDiceRolled        -= OnDiceRolled;
        GameEvents.OnStatChanged       -= OnStatChanged;
        GameEvents.OnResourcesChanged  -= OnResourcesChanged;
        GameEvents.OnPlayerActivated   -= OnPlayerActivated;
        GameEvents.OnPlayerDeactivated -= OnPlayerDeactivated;
    }

    void OnGameStarted(System.Collections.Generic.IReadOnlyList<Player> players)
        => Log("[GameStarted] " + players.Count + " jugadores");

    void OnTurnChanged(Player next, Player prev)
        => Log("[TurnChanged] " + Name(prev) + " → " + Name(next));

    void OnRoundChanged(int round)
        => Log("[RoundChanged] Ronda " + round);

    void OnTurnOrderReversed(bool reversed)
        => Log("[TurnOrderReversed] invertido=" + reversed);

    void OnDiceRolled(int value, Player roller)
        => Log("[DiceRolled] " + Name(roller) + " sacó " + value);

    void OnStatChanged(Player p, StatType type, int oldVal, int newVal)
        => Log("[StatChanged] " + Name(p) + " " + type + ": " + oldVal + " → " + newVal);

    void OnResourcesChanged(Player p, int oldVal, int newVal)
        => Log("[ResourcesChanged] " + Name(p) + " recursos: " + oldVal + " → " + newVal);

    void OnPlayerActivated(Player p)
        => Log("[PlayerActivated] " + Name(p));

    void OnPlayerDeactivated(Player p)
        => Log("[PlayerDeactivated] " + Name(p));

    static string Name(Player p) => p != null ? p.characterName : "null";

    static void Log(string msg)
        => Debug.Log("<color=#aaffaa>[EVENT] " + msg + "</color>");
}
