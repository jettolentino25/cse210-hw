// Creativity feature: Players gain a level every 100 points.
// The menu shows progress toward the next level using the saved score.
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}