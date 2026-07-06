using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Identidad")]
    public string characterName = "Jugador";
    public int playerIndex = 0;

    [Header("Estadisticas")]
    public PlayerStats stats = new PlayerStats();

    [Header("Recursos")]
    public int resources = 0;

    [Header("Estado")]
    public bool isActive = false;
    public bool hasUsedPower = false;

    void Start()
    {
        Debug.Log(characterName + " listo. Salud: " + stats.health);
    }

    public void ModifyStat(StatType type, int delta)
    {
        stats.Modify(type, delta);
        Debug.Log(characterName + " → " + type + " cambió en " + delta);
    
    }
    
    public void ModifyResources(int delta)
    {
        resources = Mathf.Max(0, resources + delta);
        Debug.Log(characterName + " → Recursos: " + resources);

    }

    public bool CheckWinCondition(int requiredResources)
    {
        return resources >= requiredResources;
    }
}
