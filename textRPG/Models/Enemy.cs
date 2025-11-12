namespace textRPG.Models;

public class Enemy : Entity
{
    public int LootLevel { get; set; }
    public bool? Arcane;
    public List<Item> LootItem { get; } = [];
    // here we import the base from entity constructor
    public Enemy(string name, int level, double health, int defense, double attack)
        : base(name, level, health, defense, attack)
    {
    }
}