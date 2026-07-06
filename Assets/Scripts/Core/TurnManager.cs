using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class TurnManager : MonoBehaviour
{

    public static TurnManager Instance { get; private set; }

    [Header("Configuración")]
    [SerializeField] private List<Player> players = new List<Player>();

    private int currentIndex = 0;
    private bool isReversed = false;

    public Player CurrentPlayer => players[currentIndex];
    public int CurrentRound {get; private set;} = 1;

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
        // Por ahora simulamos que el turno dura 2 segundos
        // Acá va a ir: tirar número → elegir planeta → sacar carta
        Debug.Log(player.characterName + " está jugando...");
        yield return new WaitForSeconds(2f);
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
