using System;

namespace Lab1Variant3
{
    public abstract class Shape
    {
        public string Name { get; protected set; }

        // Конструктор суперкласу виконує загальну логіку для всіх фігур
        protected Shape(string name)
        {
            Name = name;
            Console.WriteLine("Об'єкт створено"); // Вимога завдання
        }

        // Абстрактний метод обчислення площі (перевизначається в підкласах)
        public abstract double CalculateArea();

        // Загальний метод для виведення інформації про площу
        public void DisplayInfo()
        {
            Console.WriteLine($"Фігура: {Name} | Площа: {CalculateArea():F2}");
            Console.WriteLine("----------------------------------------");
        }
    }


    // Квадрат
    public class Square : Shape
    {
        public double Side { get; set; }

        public Square(double side) : base("Квадрат")
        {
            Side = side;
        }

        public override double CalculateArea()
        {
            return Side * Side;
        }
    }

    // Прямокутник
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height) : base("Прямокутник")
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }
    }

    // Круг
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius) : base("Круг")
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine(" Демонстрація шаблону Abstract Superclass \n");

            // Створення об'єктів фігур
            Shape square = new Square(5.0);
            square.DisplayInfo();

            Shape rectangle = new Rectangle(4.0, 6.0);
            rectangle.DisplayInfo();

            Shape circle = new Circle(3.0);
            circle.DisplayInfo();

            Shape triangle = new Triangle(6.0, 4.0);
            triangle.DisplayInfo();

            Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}