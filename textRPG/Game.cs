using System;
using textRPG;
using textRPG.Models;

namespace textRPG
{
    public class Game
    {
        private Player player;
        private Enemy enemy;

        public Game(Player player, Enemy enemy)
        {
            this.player = player;
            this.enemy = enemy;
        }

        public void Start()
        {
            Console.WriteLine($"A wild {enemy.Name} appears!");
            DisplayStats();

            while (player.Alive && enemy.Alive)
            {
                PlayerTurn();
                if (!enemy.Alive) break;

                EnemyTurn();
                if (!player.Alive) break;

                Console.WriteLine("\nPress Enter for next turn...");
                Console.ReadLine();
            }

            EndGame();
        }

        private void DisplayStats()
        {
            Console.WriteLine($"{player.Name}: {player.CurrentHealth}/{player.TotalHealth} HP, {player.TotalAttack} ATK");
            Console.WriteLine($"{enemy.Name}: {enemy.CurrentHealth}/{enemy.TotalHealth} HP, {enemy.TotalAttack} ATK");
        }

        private void PlayerTurn()
        {
            Console.WriteLine($"\n{player.Name} attacks {enemy.Name} for {player.TotalAttack} damage!");
            enemy.TakeDamage(player.TotalAttack);
            Console.WriteLine($"{enemy.Name} HP: {enemy.CurrentHealth}/{enemy.TotalHealth}");
        }

        private void EnemyTurn()
        {
            Console.WriteLine($"\n{enemy.Name} attacks {player.Name} for {enemy.TotalAttack} damage!");
            player.TakeDamage(enemy.TotalAttack);
            Console.WriteLine($"{player.Name} HP: {player.CurrentHealth}/{player.TotalHealth}");
        }

        private void EndGame()
        {
            if (player.Alive)
                Console.WriteLine($"\n{player.Name} has defeated {enemy.Name}!");
            else
                Console.WriteLine($"\n{player.Name} has fallen. Game Over.");
        }
    }
}