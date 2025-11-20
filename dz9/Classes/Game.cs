using dz9.Interfaces;
using System;
using System.Collections.Generic;

namespace dz9.Classes
{
    public abstract class Game: IGame
    {
        public string Name;
        Random random = new Random();
        public Game(string name)
        {
            Name = name;
        }
        public void GameResult(List<Team> teams)
        {
            foreach (Team team in teams)
            {
                team.Points += random.Next(1, 11);
                Console.WriteLine($"{team.Country} - {team.Points}");
            }
        }
        public void PlayGame()
        {
            Console.WriteLine($"\n\n\nКоманды играют в игру: {Name}");
        }
        public abstract void Play();
    }
}
