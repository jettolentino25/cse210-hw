using System;
using System.Collections.Generic;

public class GoalManager
{
    private readonly List<Goal> _goals = new List<Goal>();
    private int _score;

    public void Start()
    {
        while (true)
        {
            Console.WriteLine($"\nYou have {_score} points.");
            Console.WriteLine("1. Create a goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Record an event");
            Console.WriteLine("4. Quit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    RecordEvent();
                    break;
                case "4":
                case null:
                    return;
                default:
                    Console.WriteLine("Please enter a number from 1 to 4.");
                    break;
            }
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Choose a goal type: ");
        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Please choose a valid goal type.");
            return;
        }

        Console.Write("Goal name: ");
        string name = (Console.ReadLine() ?? "").Trim();
        if (name.Length == 0)
        {
            Console.WriteLine("A goal needs a name.");
            return;
        }

        Console.Write("Short description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Points per event: ");
        if (!int.TryParse(Console.ReadLine(), out int points) || points <= 0)
        {
            Console.WriteLine("Points must be a positive whole number.");
            return;
        }

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                Console.Write("How many times must you complete this goal? ");
                if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
                {
                    Console.WriteLine("The target must be a positive whole number.");
                    return;
                }

                Console.Write("Completion bonus: ");
                if (!int.TryParse(Console.ReadLine(), out int bonus) ||
                    bonus < 0 || bonus > int.MaxValue - points)
                {
                    Console.WriteLine("Enter a nonnegative bonus that fits with the event points.");
                    return;
                }

                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
        }

        Console.WriteLine("Goal created.");
    }

    private void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You haven't created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        ListGoals();

        if (_goals.Count == 0)
        {
            return;
        }

        Console.Write("Which goal did you work on? ");
        if (!int.TryParse(Console.ReadLine(), out int choice) ||
            choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Please choose a goal from the list.");
            return;
        }

        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        int earned = goal.RecordEvent();
        _score += earned;
        Console.WriteLine($"You earned {earned} points!");
    }
}