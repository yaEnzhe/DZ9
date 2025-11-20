using System;
using Tumakov9.Enums;

namespace dz9.Classes
{
    internal class Rectangle : Point
    {
        public double Width;
        public double Height;

        public Rectangle(FType figure, double x, double y, double width, double height, Color color, bool visible)
            : base(figure, x, y, color, visible)
        {
            Width = width;
            Height = height;
        }

        public double Area()
        {
            return Width * Height;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Ширина: {Width} \nВысота: {Height} \nПлощадь: {Area()}");
        }
    }
}
