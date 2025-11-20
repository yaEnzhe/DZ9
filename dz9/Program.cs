using dz9.Classes;
using static dz9.Enums.Country;
using System.Collections.Generic;

namespace dz9
{
    internal class Program
    {
        static void Main(string[] args)
        {//игры по порядку, за каждую рандомные баллы у команд, в конце баллы суммируются и выводится рейтинг.
            var teams = new List<Team>();
            var russia = new Team(Russia, 0, 15);
            teams.Add(russia);
            var france = new Team(France, 0,  15);
            teams.Add(france);
            var kazakhstan = new Team(Kazakhstan, 0, 15);
            teams.Add(kazakhstan);
            var china = new Team(China, 0, 15);
            teams.Add(china);

            var games = new List<Game>();
            var beach = new Beach("Пляж");
            games.Add(beach);
            beach.PlayGame();
            beach.Play();
            beach.GameResult(teams);

            var mousetrap = new Mousetrap("Мышеловка");
            games.Add(mousetrap);
            mousetrap.PlayGame();
            mousetrap.Play();
            mousetrap.GameResult(teams);

            var sea = new Sea("Море");
            games.Add(sea);
            sea.PlayGame();
            sea.Play();
            sea.GameResult(teams);

            var fishing = new Fishing("Рыбалка");
            games.Add(fishing);
            fishing.PlayGame();
            fishing.Play();
            fishing.GameResult(teams);

            var postmen = new Postmen("Почтальоны");
            games.Add(postmen);
            postmen.PlayGame();
            postmen.Play();
            postmen.GameResult(teams);

            var hill = new Hill("Горка");
            games.Add(hill);
            hill.PlayGame();
            hill.Play();
            hill.GameResult(teams);

            var hideAndSeek = new HideAndSeek("Прятки");
            games.Add(hideAndSeek);
            hideAndSeek.PlayGame();
            hideAndSeek.Play();
            hideAndSeek.GameResult(teams);

            var bigRaceShow = new BigRace(teams, games);
            bigRaceShow.Results(teams);
            
        }
    }
}
