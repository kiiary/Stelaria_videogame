using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Jugadores")]
    public List<Player> players = new List<Player>();

    public int  TotalPlayers  => players.Count;
    public bool GameStarted   { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (players.Count < 2 || players.Count > 4)
        {
            Debug.LogError("Necesitás entre 2 y 4 jugadores.");
            return;
        }

        StartGame();
    }

    void StartGame()
    {
        GameStarted = true;
        Debug.Log("=== STELARIA INICIADO ===");
        GameEvents.FireGameStarted(players.AsReadOnly());

        foreach (Player p in players)
        {
            Debug.Log(p.characterName + " | HP: " + p.stats.health +
                      " | INT: "  + p.stats.intelligence +
                      " | HUM: "  + p.stats.humanity);
        }
    }

    public Player GetPlayer(int index)
    {
        if (index < 0 || index >= players.Count)
        {
            Debug.LogWarning("Índice de jugador inválido: " + index);
            return null;
        }
        return players[index];
    }
}
