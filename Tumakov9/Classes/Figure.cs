using System;
using Tumakov9.Enums;
using Tumakov9.Interfaces;

namespace dz9.Classes
{
    internal abstract class Figure: IColor, IMove
    {
        public Color Color;
        public bool Visible;
        public FType FigureType;
        public Figure(FType figure, Color color, bool visible)
        {
            FigureType = figure;
            Color = color;
            Visible = visible;
        }
        public abstract double GoHorizontally(double distance);
        public abstract double GoVertically(double distance);

        public Color ChangeColor(Color newColor)
        {
            Color = newColor;
            return Color;
        }
        public bool IsVisible()
        {
            return Visible;
        }

        public virtual void Display()
        {
            Console.WriteLine($"\n\nТип: {FigureType} \nЦвет: {Color} \nСостояние: {(Visible ? "Видимый" : "Невидимый")}");
        }
    }
}
