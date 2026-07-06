using UnityEngine;

public enum StatType
{
    Health,
    Intelligence,
    Humanity
}

[System.Serializable]
public class PlayerStats

{
    public int health;
    public int intelligence;
    public int humanity;

    public int Get(StatType type)
    {
        if (type == StatType.Health)
            return health;
        if (type == StatType.Intelligence)
            return intelligence;
        if (type == StatType.Humanity)
            return humanity;
        return 0;
    }

    public void Modify(StatType type, int delta)
    {
        if (type == StatType.Health)
            health = Mathf.Max(0, health + delta);
        if (type == StatType.Intelligence)
            intelligence = Mathf.Max(0, intelligence + delta);
        if (type == StatType.Humanity)
            humanity = Mathf.Max(0, humanity + delta);
    }
}   