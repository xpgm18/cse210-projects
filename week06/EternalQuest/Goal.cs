//
// Author: Geoffrey McIntyre
// Week 6 Eternal Quest project
//
using System;
public abstract class Goal
{
    protected string _goalName;
    protected string _desc;
    protected int _points;
    public Goal(string goalName, string desc, int points)
    {
        _goalName = goalName;
        _desc = desc;
        _points = points;
    }
    public abstract int RecordEvent();
    public abstract bool IsComplete();
    //The below method should provide all of the details of a goal in a 
    // way that is easy to save to a file, and then load later.
    public abstract string GenerateOutputRecord();  // = GetStringRepresentation in all 3 sub classes
    // The below method should return the details of a goal that could be 
    // shown in a list. It should include the checkbox, the short name, 
    // and description. Then in the case of the ChecklistGoal class, it should be 
    // overridden to show the number of times the goal has been accomplished so far.
    public virtual string GenerateDetailLine()  // = GetDetailsString in Goal and overridden in ChecklistGaol
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_goalName} ({_desc})";
    }
    public string GetShortName()
    {
        return _goalName;
    }
}