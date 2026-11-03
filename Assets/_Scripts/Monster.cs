using UnityEngine;

public enum Element
{
    Fire, Water, Earth, Air
}

[System.Serializable]
public class Resistance
{
    public Element element;
    [Range(0, 100)] public int percent;
}

[CreateAssetMenu(fileName = "newMonster", menuName = "ScriptableObject/Monster")]
public class Monster : ScriptableObject
{
    public const int maxLife = 200;
    public const int defaultLife = 50;
    public const int defaultAttack = 10;

    public string monsterName;
    
    public Sprite icon;

    [Range(1, maxLife)] public int life = defaultLife;
    public int attack = defaultAttack;

    public Resistance[] resistances = new Resistance[0];

    public int GetDamageTaken(Element pElement, int pPower)
    {
        int lPercent = 0;
        foreach (Resistance lResistance in resistances)
        {
            if (lResistance.element == pElement && lResistance.percent > lPercent)
                lPercent = lResistance.percent;
        }

        return pPower * (100 - lPercent) / 100;
    }
}
