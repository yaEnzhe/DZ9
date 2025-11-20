using System;

namespace dz9.Classes
{
    internal class Mousetrap: Game
    {
        public string Name;
        public Mousetrap(string name) : base(name)
        {
        }
        public override void Play()
        {
            Console.WriteLine($"Команды стараются поймать как можно больше мышей");
        }
    }
}
