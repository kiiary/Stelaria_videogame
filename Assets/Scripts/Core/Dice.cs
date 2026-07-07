[System.Serializable]
public class Dice
{
    public int sides = 6;

    public int Roll() => UnityEngine.Random.Range(1, sides + 1);
}
