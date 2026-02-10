using System;

namespace ConsoleApp9
{
    public class Shape
    {
        public abstract double Area { get; }
        public abstract double Perimeter { get; }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Площадь: {Area}, Периметр: {Perimeter}");
        }
    }

    class Circle : Shape
    {
        public double R;
        public Circle(double r) { R = r; }
        public override double Area => Math.PI * R * R;
        public override double Perimeter => 2 * Math.PI * R;
    }

    class Rectangle : Shape
    {
        public double W, H;
        public Rectangle(double w, double h) { W = w; H = h; }
        public override double Area => W * H;
        public override double Perimeter => 2 * (W + H);
    }

}
