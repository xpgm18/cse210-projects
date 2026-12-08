//
// Author: Geoffrey McIntyre
// Week 7: Exercise Tracking Program -- Running sub class
//
using System;
public class Running : Activity
{
    protected double _distance;
    public Running(int activityMinutes, double distance) : base(activityMinutes)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return _distance / _activityMinutes * 60;
    }
    public override double GetPace()
    {
        return _activityMinutes / _distance;
    }
}