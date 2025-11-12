public class Rune
{
    public string Name { get; set; }
    public double AttackBonus { get; set; }
    public double DefenseBonus { get; set; }
    public double HealthBonus { get; set; }

    public Rune(string name, double attack = 0, double defense = 0, double health = 0)
    {
        Name = name;
        AttackBonus = attack;
        DefenseBonus = defense;
        HealthBonus = health;
    }
}