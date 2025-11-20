using System;
using Tumakov9.Enums;

namespace dz9.Classes
{
    internal class Point: Figure
    {
        public double X;
        public double Y;

        public Point(FType figure, double x, double y, Color color, bool visible) : base(figure, color, visible)
        {
            X = x;
            Y = y;
        }

        public override double GoHorizontally(double distance)
        {
            X += distance;
            return X;
        }

        public override double GoVertically(double distance)
        {
            Y += distance;
            return Y;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Координаты: ({X}, {Y})");
        }
    }
}
