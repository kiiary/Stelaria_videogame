using System;
using System.Collections.Generic;

public static class GameEvents
{
    public static event Action<IReadOnlyList<Player>>      OnGameStarted;       // carries the full player list
    public static event Action<Player, Player>             OnTurnChanged;       // (newPlayer, prevPlayer)
    public static event Action<int>                        OnRoundChanged;      // newRound
    public static event Action<bool>                       OnTurnOrderReversed; // isNowReversed
    public static event Action<int, Player>                OnDiceRolled;        // (value, roller)
    public static event Action<Player, StatType, int, int> OnStatChanged;       // (player, type, oldVal, newVal)
    public static event Action<Player, int, int>           OnResourcesChanged;  // (player, oldVal, newVal)
    public static event Action<Player>                     OnPlayerActivated;
    public static event Action<Player>                     OnPlayerDeactivated;

    public static void FireGameStarted(IReadOnlyList<Player> players)          => OnGameStarted?.Invoke(players);
    public static void FireTurnChanged(Player next, Player prev)               => OnTurnChanged?.Invoke(next, prev);
    public static void FireRoundChanged(int round)                             => OnRoundChanged?.Invoke(round);
    public static void FireTurnOrderReversed(bool reversed)                    => OnTurnOrderReversed?.Invoke(reversed);
    public static void FireDiceRolled(int value, Player roller)                => OnDiceRolled?.Invoke(value, roller);
    public static void FireStatChanged(Player p, StatType t, int ov, int nv)  => OnStatChanged?.Invoke(p, t, ov, nv);
    public static void FireResourcesChanged(Player p, int ov, int nv)         => OnResourcesChanged?.Invoke(p, ov, nv);
    public static void FirePlayerActivated(Player p)                           => OnPlayerActivated?.Invoke(p);
    public static void FirePlayerDeactivated(Player p)                         => OnPlayerDeactivated?.Invoke(p);
}
