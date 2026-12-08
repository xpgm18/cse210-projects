//
// Author: Geoffrey McIntyre
// Week 7: Exercise Tracking Program -- Cycling sub class
//
using System;
public class Cycling : Activity
{
    protected double _speed;
    public Cycling(int activityMinutes, double speed) : base(activityMinutes)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        // Kilometers = km per hour × hours
        return _speed * _activityMinutes / 60.0;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        // Minutes per kilometer
        return 60.0 / _speed;
    }
}