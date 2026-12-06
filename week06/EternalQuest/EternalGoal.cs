//
// Author: Geoffrey McIntyre
// Week 6 Eternal Quest project
//
using System;
public class EternalGoal : Goal
{
        public EternalGoal(string goalName, string desc, int points) : 
        base(goalName, desc, points)
    {
    }
    public override int RecordEvent()
    {
        return _points;
    }
    public override bool IsComplete()
    {
        return false;   // Eternal goals are never complete
    }
    //The below method should provide all of the details of a goal in a 
    // way that is easy to save to a file, and then load later.
    public override string GenerateDetailLine()
    {
        return base.GenerateDetailLine();
    }
    public override string GenerateOutputRecord()  // = GetStringRepresentation in all 3 sub classes
    {
        //EternalGoal:Study the scriptures,Study for at least 10 minutes,50
        return  $"EternalGoal:{_goalName},{_desc},{_points}"; 
    }
}