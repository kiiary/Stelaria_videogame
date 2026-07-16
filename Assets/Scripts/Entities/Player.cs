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
        int oldVal = stats.Get(type);
        stats.Modify(type, delta);
        Debug.Log(characterName + " → " + type + " cambió en " + delta);
        GameEvents.FireStatChanged(this, type, oldVal, stats.Get(type));
    }

    public void ModifyResources(int delta)
    {
        int oldVal = resources;
        resources = Mathf.Max(0, resources + delta);
        Debug.Log(characterName + " → Recursos: " + resources);
        GameEvents.FireResourcesChanged(this, oldVal, resources);
    }

    public bool CheckWinCondition(int requiredResources)
    {
        return resources >= requiredResources;
    }
}
