//
// Author: Geoffrey McIntyre
// Week 6 Eternal Quest project
//
using System;
public class SimpleGoal : Goal
{
    private bool _isComplete;
    public SimpleGoal(string goalName, string desc, int points) :
        base(goalName, desc, points)
    {
        _isComplete = false;
    }
    public override int RecordEvent()
    {
        if (_isComplete)
            return 0;

        _isComplete = true;
        return _points;
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }
    //The below method should provide all of the details of a goal in a 
    // way that is easy to save to a file, and then load later.
    public override string GenerateDetailLine()
    {
        //Sample line: SimpleGoal:Give a talk,Speak in Sacrament meeting when asked,100,True
        return base.GenerateDetailLine();
    }
    public override string GenerateOutputRecord()  // = GetStringRepresentation in all 3 sub classes
    {
        //SimpleGoal:Give a talk,Speak in Sacrament meeting when asked,100,True
        return $"SimpleGoal:{_goalName},{_desc},{_points},{_isComplete}";
    }
    public void SetComplete(bool isComplete)
    {
        _isComplete = isComplete;
    }
}