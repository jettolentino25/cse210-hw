using System;

class Program
{
    static void Main(string[] args)
    {
        Goal goal = new SimpleGoal("Finish a project", "Submit my final draft", 100);

        Console.WriteLine(goal.GetDetailsString());
        Console.WriteLine($"Points earned: {goal.RecordEvent()}");
        Console.WriteLine(goal.GetDetailsString());
        Console.WriteLine($"Points earned on a second attempt: {goal.RecordEvent()}");
        Console.WriteLine($"Points earned on a second attempt: {goal.RecordEvent()}");
    }
}