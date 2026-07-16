using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [Header("Configuración")]
    [SerializeField] private List<Player> players = new List<Player>();
    [SerializeField] private Dice dice = new Dice();

    [Header("Debug")]
    [SerializeField] public bool pauseLoop = false;

    private int  currentIndex = 0;
    private bool isReversed   = false;

    public Player CurrentPlayer => players[currentIndex];
    public int    CurrentRound  { get; private set; } = 1;
    public int    LastRoll      { get; private set; } = 0;
    public int    RollId        { get; private set; } = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if ((players == null || players.Count == 0) && GameManager.Instance != null)
            players = GameManager.Instance.players;
        StartCoroutine(GameLoop());
    }

    IEnumerator GameLoop()
    {
        Debug.Log("=== TURNO " + CurrentRound + " ===");

        while (true)
        {
            while (pauseLoop) yield return null;

            Player current = players[currentIndex];
            current.isActive = true;
            GameEvents.FirePlayerActivated(current);

            Debug.Log("--- Turno de: " + current.characterName + " ---");

            yield return StartCoroutine(PlayerTurn(current));

            GameEvents.FirePlayerDeactivated(current);
            current.isActive = false;

            Player prev = current;
            AdvanceTurn();
            GameEvents.FireTurnChanged(players[currentIndex], prev);

            yield return new WaitForSeconds(1f);
        }
    }

    IEnumerator PlayerTurn(Player player)
    {
        // Also check pause here so enabling it mid-turn stops the roll from firing
        while (pauseLoop) yield return null;

        int roll = dice.Roll();
        LastRoll = roll;
        RollId++;
        Debug.Log(player.characterName + " tiró el dado: " + roll);
        GameEvents.FireDiceRolled(roll, player);
        yield return new WaitForSeconds(1f);
        Debug.Log(player.characterName + " terminó su turno.");
    }

    void AdvanceTurn()
    {
        if (isReversed)
            currentIndex = (currentIndex - 1 + players.Count) % players.Count;
        else
            currentIndex = (currentIndex + 1) % players.Count;

        if (currentIndex == 0)
        {
            CurrentRound++;
            Debug.Log("=== TURNO " + CurrentRound + " ===");
            GameEvents.FireRoundChanged(CurrentRound);
        }
    }

    public void ReverseOrder()
    {
        isReversed = !isReversed;
        Debug.Log("Orden de turnos invertido: " + isReversed);
        GameEvents.FireTurnOrderReversed(isReversed);
    }
}
