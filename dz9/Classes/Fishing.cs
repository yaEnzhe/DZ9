using System;

namespace dz9.Classes
{
    internal class Fishing: Game
    {
        public string Name;
        public Fishing(string name) : base(name)
        {
        }
        public override void Play()
        {
            Console.WriteLine($"Команды ловят рыбу");
        }
    }
}
