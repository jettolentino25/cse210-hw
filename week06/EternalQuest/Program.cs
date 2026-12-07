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

        Goal eternal = new EternalGoal("Read scriptures", "Read one chapter", 10);

        Console.WriteLine($"Eternal points: {eternal.RecordEvent()}, {eternal.RecordEvent()}");
        Console.WriteLine(eternal.GetDetailsString());

        Goal checklist = new ChecklistGoal("Exercise", "Go for a walk", 20, 3, 50);

        for (int attempt = 1; attempt <= 4; attempt++)
        {
            Console.WriteLine($"Attempt {attempt}: {checklist.RecordEvent()} points");
            Console.WriteLine(checklist.GetDetailsString());
        }
    }
}