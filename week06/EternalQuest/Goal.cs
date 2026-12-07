public abstract class Goal
{
    private readonly string _name;
    private readonly string _description;
    private readonly int _points;

    protected Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _name;
    }

    protected int GetPoints()
    {
        return _points;
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    protected string SaveGoalData(string goalType, params string[] progress)
    {
        string[] fields = new string[4 + progress.Length];
        fields[0] = goalType;
        fields[1] = _name;
        fields[2] = _description;
        fields[3] = _points.ToString();
        System.Array.Copy(progress, 0, fields, 4, progress.Length);

        return System.Text.Json.JsonSerializer.Serialize(fields);
    }

    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_name} ({_description})";
    }
}