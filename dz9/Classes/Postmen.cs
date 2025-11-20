using System;

namespace dz9.Classes
{
    internal class Postmen: Game
    {
        public string Name;
        public Postmen(string name) : base(name)
        {
        }
        public override void Play()
        {
            Console.WriteLine($"Команды доставляют посылки на скорость");
        }
    }
}
