//
// Author: Geoffrey McIntyre
// Week 7: Exercise Tracking Program -- Swimming sub class
//
using System;
public class Swimming : Activity
{
    protected double _numberOfLaps;
    public Swimming(int activityMinutes, double numberOfLaps) : base(activityMinutes)
    {
        _numberOfLaps = numberOfLaps;
    }
    public override double GetDistance()
    {
        // Each lap is 50 meters, or 0.05 kilometers.
        return _numberOfLaps * 0.05;
    }

    public override double GetSpeed()
    {
        // Kilometers per hour
        return GetDistance() / _activityMinutes * 60;
    }

    public override double GetPace()
    {
        // Minutes per kilometer
        return _activityMinutes / GetDistance();
    }
}