using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class GoalManager
{
    private readonly List<Goal> _goals = new List<Goal>();
    private const string SaveFile = "eternal-quest-save.txt";
    private long _score;

    public void Start()
    {
        while (true)
        {
            const int pointsPerLevel = 100;
            long level = 1 + _score / pointsPerLevel;
            long pointsIntoLevel = _score % pointsPerLevel;

            Console.WriteLine($"\nYou have {_score} points. Level {level}.");
            Console.WriteLine($"Progress toward Level {level + 1}: {pointsIntoLevel}/{pointsPerLevel} points.");
            Console.WriteLine("1. Create a goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Record an event");
            Console.WriteLine("4. Save goals");
            Console.WriteLine("5. Load goals");
            Console.WriteLine("6. Quit");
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
                    SaveGoals();
                    break;
                case "5":
                    LoadGoals();
                    break;
                case "6":
                case null:
                    return;
                default:
                    Console.WriteLine("Please enter a number from 1 to 6.");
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
    private void SaveGoals()
    {
        List<string> lines = new List<string> { _score.ToString() };

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        try
        {
            File.WriteAllLines(SaveFile, lines);
            Console.WriteLine($"Saved goals and score to {Path.GetFullPath(SaveFile)}.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not save goals: {ex.Message}");
        }
    }

    private void LoadGoals()
    {
        try
        {
            string[] lines = File.ReadAllLines(SaveFile);
            if (lines.Length == 0 ||
                !long.TryParse(lines[0], out long savedScore) || savedScore < 0)
            {
                throw new FormatException("The save file is missing a valid score.");
            }

            List<Goal> savedGoals = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                savedGoals.Add(ReadGoal(lines[i]));
            }

            _goals.Clear();
            _goals.AddRange(savedGoals);
            _score = savedScore;
            Console.WriteLine("Goals and score loaded.");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("No save file found. Save your goals first.");
        }
        catch (Exception ex) when (ex is IOException ||
                                   ex is UnauthorizedAccessException ||
                                   ex is JsonException ||
                                   ex is FormatException)
        {
            Console.WriteLine($"Could not load goals: {ex.Message}");
        }
    }

    private static Goal ReadGoal(string line)
    {
        string[] fields = JsonSerializer.Deserialize<string[]>(line)
            ?? throw new FormatException("A saved goal is empty.");

        if (fields.Length < 4 || string.IsNullOrWhiteSpace(fields[1]) ||
            !int.TryParse(fields[3], out int points) || points <= 0)
        {
            throw new FormatException("A saved goal has invalid details.");
        }

        string name = fields[1];
        string description = fields[2] ?? "";

        switch (fields[0])
        {
            case "SimpleGoal" when fields.Length == 5 &&
                bool.TryParse(fields[4], out bool isComplete):
                return new SimpleGoal(name, description, points, isComplete);

            case "EternalGoal" when fields.Length == 4:
                return new EternalGoal(name, description, points);

            case "ChecklistGoal" when fields.Length == 7 &&
                int.TryParse(fields[4], out int target) && target > 0 &&
                int.TryParse(fields[5], out int bonus) &&
                bonus >= 0 && bonus <= int.MaxValue - points &&
                int.TryParse(fields[6], out int count) && count >= 0 && count <= target:
                return new ChecklistGoal(name, description, points, target, bonus, count);

            default:
                throw new FormatException("A saved goal has an invalid type or progress.");
        }
    }
}