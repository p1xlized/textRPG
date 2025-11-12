using System;
using textRPG.Models;

namespace textRPG
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create runes
            var fireRune = new Rune("Fire Rune", attack: 5);
            var stoneRune = new Rune("Stone Rune", defense: 3, health: 10);

            // Create player and add runes
            var player = new Player("Arthur", 1, 100, 10, 5);
            player.Modifiers.Add(fireRune);
            player.Modifiers.Add(stoneRune);

            // Create enemy
            var goblin = new Enemy("Goblin", 1, 50, 8, 3);

            // Instantiate game and start
            var game = new Game(player, goblin);
            game.Start();
        }
    }
}