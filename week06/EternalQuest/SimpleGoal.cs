public class SimpleGoal : Goal
{
    private bool _isComplete;

    public override string GetStringRepresentation()
    {
        return SaveGoalData("SimpleGoal", _isComplete.ToString());
    }

    public override int RecordEvent()

    {
        if (_isComplete)
        {
            return 0;
        }

        _isComplete = true;
        return GetPoints();
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }
}