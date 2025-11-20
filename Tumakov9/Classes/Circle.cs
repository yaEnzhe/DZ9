using System;
using Tumakov9.Enums;

namespace dz9.Classes
{
    internal class Circle: Point
    {
        public double Radius;

        public Circle(FType figure, double x, double y, double radius, Color color, bool visible)
            : base(figure, x, y, color, visible)
        {
            Radius = radius;
        }

        public double Area()
        {
            return Math.PI * Radius * Radius;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Радиус: {Radius} \nПлощадь: {Area()}");
        }
    }
}
