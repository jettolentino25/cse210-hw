using System;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("Red", 4);
        Console.WriteLine(square.GetColor());
        Console.WriteLine(square.GetArea());

        Rectangle rectangle = new Rectangle("Blue", 3, 5);
        Console.WriteLine($"{rectangle.GetColor()}: {rectangle.GetArea():F2}");

        Circle circle = new Circle("Green", 2);
        Console.WriteLine($"{circle.GetColor()}: {circle.GetArea():F2}");
    }
}