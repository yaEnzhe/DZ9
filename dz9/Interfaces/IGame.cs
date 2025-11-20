using dz9.Classes;
using System.Collections.Generic;

namespace dz9.Interfaces
{
    public interface IGame
    {
        void PlayGame();
        void GameResult(List<Team> teams);
        void Play();
    }
}
