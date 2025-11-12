namespace textRPG.Models;

public enum ItemType
{
    Sword,
    Shield,
    Potion,
    Bow
}

public class Item
{
    public string Name { get; set; }
    public ItemType Type { get; set; }
    public int Weight { get; set; }

    // Optional bonuses
    public double? BonusAttack { get; set; }
    public double? BonusDefense { get; set; }
    public double? BonusHealth { get; set; }

    public Item(string name, ItemType type, int weight, 
        double? bonusAttack = null, 
        double? bonusDefense = null, 
        double? bonusHealth = null)
    {
        Name = name;
        Type = type;
        Weight = weight;
        BonusAttack = bonusAttack;
        BonusDefense = bonusDefense;
        BonusHealth = bonusHealth;
    }
}