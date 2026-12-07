public class ChecklistGoal : Goal
{
    private readonly int _target;
    private readonly int _bonus;
    private int _completedCount;

    public ChecklistGoal(string name, string description, int points,
    int target, int bonus, int completedCount = 0)
    : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _completedCount = completedCount;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        _completedCount++;
        return GetPoints() + (IsComplete() ? _bonus : 0);
    }

    public override bool IsComplete()
    {
        return _completedCount >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} — Completed {_completedCount}/{_target} times";
    }
    public override string GetStringRepresentation()
    {
        return SaveGoalData(
            "ChecklistGoal",
            _target.ToString(),
            _bonus.ToString(),
            _completedCount.ToString());
    }
}