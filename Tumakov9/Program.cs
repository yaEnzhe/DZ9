using System;
using dz9.Classes;
using static Tumakov9.Enums.Color;

namespace Tumakov9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //10.1
            Console.WriteLine("#10.1");
            Console.WriteLine("(ACipher) Введите строку для зашифровки: ");
            var strEncodeA = new ACipher(Console.ReadLine());
            strEncodeA.Encode();
            Console.WriteLine("\n(ACipher) Введите строку для расшифровки: ");
            var strDecodeA = new ACipher(Console.ReadLine());
            strDecodeA.Decode();

            Console.WriteLine("\n(BCipher) Введите строку для зашифровки: ");
            var strEncodeB = new BCipher(Console.ReadLine());
            Console.WriteLine($"Строка зашифрована: ");
            strEncodeB.Encode();
            Console.WriteLine("\n(BCipher) Введите строку для расшифровки: ");
            var strDecodeB = new BCipher(Console.ReadLine());
            Console.WriteLine($"Строка расшифрована: ");
            strDecodeB.Decode();
            

            //10.1 dz
            Console.WriteLine("\n#10.1 dz");
            var point = new Point(Enums.FType.Point, 10, 20, Red, true);
            point.Display();
            point.GoHorizontally(4);
            point.ChangeColor(Green);
            Console.WriteLine($"Новый цвет: {point.Color}\nПосле передвижения: ({point.X}, {point.Y})");

            var circle = new Circle(Enums.FType.Circle, 15, 25, 4.5, Blue, true);
            circle.Area();
            circle.Display();
            circle.GoVertically(-8);
            Console.WriteLine($"После передвижения: ({circle.X}, {circle.Y})");

            var rect = new Rectangle(Enums.FType.Rectangle, 30, 40, 5, 6, Yellow, false);
            rect.Area();
            rect.Display();
            rect.ChangeColor(Red);
            rect.GoHorizontally(4);
            Console.WriteLine($"Новый цвет: {rect.Color}\nПосле передвижения: ({rect.X}, {rect.Y})");

            Console.ReadKey();
        }
    }
}
