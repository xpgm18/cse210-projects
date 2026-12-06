//
// Author: Geoffrey McIntyre
// Week 6 Eternal Quest project
//
using System;
public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    public ChecklistGoal(
        string goalName, 
        string desc, 
        int points, 
        int target, 
        int bonus) :
        base(goalName, desc, points)
    {
        _bonus = bonus;
        _target = target;
        _amountCompleted = 0;
    }
    public override int RecordEvent()
    {
        if (IsComplete())
        return 0;

    _amountCompleted++;

    if (_amountCompleted == _target)
        return _points + _bonus;

    return _points;
    }
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;     // Interesting C# shorthand
        // if (_amountCompleted >= _target)
        //     return true;
        // else
        //     return false;
    }
    //The below method should provide all of the details of a goal in a 
    // way that is easy to save to a file, and then load later.
    public override string GenerateOutputRecord()  // = GetStringRepresentation in all 3 sub classes
    {
        // ChecklistGoal:Attend the temple,attend and perform any ordinance,50,3,500,1
        return $"ChecklistGoal:{_goalName},{_desc},{_points},{_target},{_bonus},{_amountCompleted}";
    }
    public override string GenerateDetailLine()   // = GetDetailsString in Goal and overridden in ChecklistGaol
    {
        return base.GenerateDetailLine() +
        $" -- Currently completed: {_amountCompleted}/{_target}";
    }
    public void SetAmountCompleted(int amountCompleted)
    {
        _amountCompleted = amountCompleted;
    }
}