
namespace textRPG.Models
{
    // Base class for all characters
    public abstract class Entity
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public double BaseHealth { get; set; }
        public int BaseDefense { get; set; }
        public double BaseAttack { get; set; }
        public bool Alive { get;  set; } = true;

        // Current health
        public double CurrentHealth { get; set; }

        // List of modifiers (runes) - only for players
        public List<Rune> Modifiers { get; } = [];

        // Total stats including modifiers
        public virtual double TotalAttack => BaseAttack + Modifiers.Sum(m => m.AttackBonus);
        public virtual double TotalDefense => BaseDefense + Modifiers.Sum(m => m.DefenseBonus);
        public virtual double TotalHealth => BaseHealth + Modifiers.Sum(m => m.HealthBonus);

        protected Entity(string name, int level, double health, int defense, double attack, bool alive = true)
        {
            Name = name;
            Level = level;
            BaseHealth = health;
            BaseDefense = defense;
            BaseAttack = attack;
            CurrentHealth = BaseHealth;
            Alive = alive;
        }

        // Take damage
        public virtual void TakeDamage(double amount)
        {
            CurrentHealth -= amount;
            if (CurrentHealth < 0)
                CurrentHealth = 0;
        }

        // Heal
        public virtual void Heal(double amount)
        {
            CurrentHealth += amount;
            if (CurrentHealth > TotalHealth)
                CurrentHealth = TotalHealth;
        }
        //
        public virtual void Death()
        {
            if (CurrentHealth <= 0)
            {
                Alive = false;
            }
        }
    }
}