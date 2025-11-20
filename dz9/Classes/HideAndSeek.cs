using System;

namespace dz9.Classes
{
    internal class HideAndSeek: Game
    {
        public string Name;
        public HideAndSeek(string name) : base(name)
        {
        }
        public override void Play()
        {
            Console.WriteLine($"Команды прячутся...");
        }
    }
}
