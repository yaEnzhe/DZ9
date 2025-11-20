using System;

namespace dz9.Classes
{
    internal class Sea: Game
    {
        public Sea(string name) : base(name)
        {
        }
        public override void Play()
        {
            Console.WriteLine($"Команды должны пронести как можно больше воды в ведрах");
        }
    }
}
