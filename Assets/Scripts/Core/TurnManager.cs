using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class TurnManager : MonoBehaviour
{

    public static TurnManager Instance { get; private set; }

    [Header("Configuración")]
    [SerializeField] private List<Player> players = new List<Player>();
    [SerializeField] private Dice dice = new Dice();

    private int currentIndex = 0;
    private bool isReversed = false;

    public Player CurrentPlayer => players[currentIndex];
    public int CurrentRound { get; private set; } = 1;
    public int LastRoll     { get; private set; } = 0;
    public int RollId       { get; private set; } = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(GameLoop());
    }

    IEnumerator GameLoop()
    {
        Debug.Log("=== TURNO " + CurrentRound + " ==="); 

        while (true)
        {
            Player current = players[currentIndex];
            current.isActive = true;

            Debug.Log("--- Turno de: " + current.characterName + " ---");

            yield return StartCoroutine(PlayerTurn(current));

            current.isActive = false;
            AdvanceTurn();

            yield return new WaitForSeconds(1f);
        }
    }

    IEnumerator PlayerTurn(Player player)
    {
        int roll = dice.Roll();
        LastRoll = roll;
        RollId++;
        Debug.Log(player.characterName + " tiró el dado: " + roll);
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
        }
    }
    
    public void ReverseOrder()
    {
        isReversed = !isReversed;
        Debug.Log("Orden de turnos invertido: " + isReversed);
    }
}
