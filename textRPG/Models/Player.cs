namespace textRPG.Models;

public class Player : Entity
{
    public List<Item> Inventory { get; } = [];

    public Player(string name, int level, double health, int attack, double defense)
        : base(name, level, health, attack, defense)
    {
    }

    // Total stats include only non-null item bonuses
    public double TotalAttack  => BaseAttack  + Inventory.Sum(i => i.BonusAttack ?? 0);
    public double TotalDefense => BaseDefense + Inventory.Sum(i => i.BonusDefense ?? 0);
    public double TotalHealth  => BaseHealth  + Inventory.Sum(i => i.BonusHealth ?? 0);
    
    
}

