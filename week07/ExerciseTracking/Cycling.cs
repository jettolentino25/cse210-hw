using System;

public class Cycling : Activity
{
    private readonly double _speedKph;

    public Cycling(DateTime date, int minutes, double speedKph)
        : base(date, minutes)
    {
        _speedKph = speedKph;
    }

    public override double GetDistance()
    {
        return GetSpeed() * GetMinutes() / 60.0;
    }

    public override double GetSpeed()
    {
        return _speedKph;
    }

    public override double GetPace()
    {
        return 60.0 / GetSpeed();
    }
}