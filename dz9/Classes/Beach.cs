using System;

namespace dz9.Classes
{
    internal class Beach: Game
    {
        public Beach(string name) : base(name)
        {
        }

        public override void Play()
        {
            Console.WriteLine($"Команды строят замки из песка");
        }
    }
}
