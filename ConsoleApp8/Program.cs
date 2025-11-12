using System;

namespace OOP_Lab
{
    // ФІГУРИ

    class Figure
    {
        public virtual double CalculateArea() => 0;
        public virtual double CalculatePerimeter() => 0;
    }

    class Circle : Figure
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double CalculateArea() => Math.PI * Radius * Radius;
        public override double CalculatePerimeter() => 2 * Math.PI * Radius;
    }

    class Rectangle : Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea() => Width * Height;
        public override double CalculatePerimeter() => 2 * (Width + Height);
    }

    //ФРУКТИ 

    class Fruit
    {
        public string Name { get; set; }

        public Fruit(string name)
        {
            Name = name;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Фрукт: {Name}");
        }
    }

    class Apple : Fruit
    {
        public string Variety { get; set; }
        public string Color { get; set; }

        public Apple(string name, string variety, string color) : base(name)
        {
            Variety = variety;
            Color = color;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Фрукт: {Name}, Сорт: {Variety}, Колір: {Color}");
        }
    }

    class Pear : Fruit
    {
        public string Variety { get; set; }
        public string Color { get; set; }

        public Pear(string name, string variety, string color) : base(name)
        {
            Variety = variety;
            Color = color;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Фрукт: {Name}, Сорт: {Variety}, Колір: {Color}");
        }
    }

    //ТВАРИНИ

    public abstract class Animal
    {
        public float Weight { get; set; }
        public string Color { get; set; }

        public Animal(string color, float weight)
        {
            Color = color;
            Weight = weight;
        }

        public abstract string MakeSound();
    }

    public abstract class AnimalWithTail : Animal
    {
        public float TailLength { get; set; }

        public AnimalWithTail(string color, float weight, float tailLength)
            : base(color, weight)
        {
            TailLength = tailLength;
        }
    }

    public class Cat : AnimalWithTail
    {
        public Cat(string color, float weight, float tailLength)
            : base(color, weight, tailLength)
        {
        }

        private string Purr() => "purrrrrrrr";
        private string Meow() => "Meow";

        public override string MakeSound() => Purr() + Meow();

        public override string ToString()
        {
            return $"This is a Cat, Color = {Color}, Weight = {Weight}, TailLength = {TailLength}";
        }
    }

    public class Dog : AnimalWithTail
    {
        public Dog(string color, float weight, float tailLength)
            : base(color, weight, tailLength)
        {
        }

        public override string MakeSound() => "Woof";

        public override string ToString()
        {
            return $"This is a Dog, Color = {Color}, Weight = {Weight}, TailLength = {TailLength}";
        }
    }

    //MAIN

    class Program
    {
        static void Main(string[] args)
        {
            //Фігури
            Console.WriteLine("=== Фігури ===");
            Circle circle = new Circle(5);
            Rectangle rect = new Rectangle(4, 7);

            Console.WriteLine($"Коло: Площа = {circle.CalculateArea():F2}, Периметр = {circle.CalculatePerimeter():F2}");
            Console.WriteLine($"Прямокутник: Площа = {rect.CalculateArea():F2}, Периметр = {rect.CalculatePerimeter():F2}");

            //фРУКТИ
            Console.WriteLine("\n=== Фрукти ===");
            Fruit fruit = new Fruit("Фрукт");
            Apple apple = new Apple("Яблуко", "Голден", "Жовтий");
            Pear pear = new Pear("Груша", "Конференція", "Зелена");

            fruit.PrintInfo();
            apple.PrintInfo();
            pear.PrintInfo();

            //Тварини
            Console.WriteLine("\n=== Тварини ===");
            Cat cat = new Cat("Сірий", 4.2f, 25.5f);
            Dog dog = new Dog("Коричневий", 12.3f, 30f);

            Console.WriteLine(cat.ToString());
            Console.WriteLine($"Звук кота: {cat.MakeSound()}");

            Console.WriteLine(dog.ToString());
            Console.WriteLine($"Звук собаки: {dog.MakeSound()}");
        }
    }
}
