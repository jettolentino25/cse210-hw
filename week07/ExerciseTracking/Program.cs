using System;

class Program
{
    static void Main(string[] args)
    {
        Activity run = new Running(new DateTime(2022, 11, 3), 30, 4.8);
        Console.WriteLine(run.GetSummary());
        Activity ride = new Cycling(new DateTime(2022, 11, 4), 45, 20.0);
        Console.WriteLine(ride.GetSummary());
    }
}