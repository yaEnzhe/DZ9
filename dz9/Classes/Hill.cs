using System;

namespace dz9.Classes
{
    internal class Hill: Game
    {
        public string Name;
        public Hill(string name) : base(name)
        {
        }
        public override void Play()
        {
            Console.WriteLine($"Команды взбираются на горку");
        }
    }
}
