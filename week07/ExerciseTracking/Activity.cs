//
// Author: Geoffrey McIntyre
// Week 7: Exercise Tracking Program -- Base Activity Super Class
//
using System;
using System.Collections.Generic;
public abstract class Activity
{
    protected string _date;
    protected int _activityMinutes;
    public Activity(int activityMinutes)
    {
        _activityMinutes = activityMinutes;
        _date = DateTime.Now.ToString("dd MMM yyyy",System.Globalization.CultureInfo.GetCultureInfo("en-US"));   }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public string GetSummary()
    {
        // 03 Nov 2022 Running (30 min): Distance 4.8 km, Speed: 9.7 kph, Pace: 6.25 min per km
        string activityName = GetType().Name;
        return $"{_date} {activityName} ({_activityMinutes} min): " +
               $"Distance: {GetDistance():F1} km, " +
               $"Speed: {GetSpeed():F1} kph, " +
               $"Pace: {GetPace():F2} min per km";
    }
}