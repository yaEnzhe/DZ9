using dz9.Interfaces;
using System;
using System.Collections.Generic;

namespace dz9.Classes
{
    public class BigRace
    {
        private List<Team> teams;
        private List<Game> games;

        public BigRace(List<Team> teams, List<Game> games)
        {
            this.teams = teams;
            this.games = games;
        }

        // Метод для проведения игр
        public void Results(List<Team> teams)
        {
            Console.WriteLine("\nРезультаты гонок: ");
            foreach(Team team in teams)
            {
                Console.WriteLine($"{team.Country} - {team.Points}");
            }
            Console.WriteLine("\nБОЛЬШИЕ ГОНКИ ЗАВЕРШЕНЫ");
        }
    }
}
