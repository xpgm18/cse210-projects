//
// Author: Geoffrey McIntyre
// Week 7: Exercise Tracking Program
//
using System;
using System.Collections.Generic;

class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Exercise Tracking Program.");
        List<Activity> activities = new List<Activity>();

        Running r1 = new Running(30, 4.8);
        activities.Add(r1);
        Running r2 = new Running(8, 3.2);
        activities.Add(r2);

        Cycling c1 = new Cycling(30, 20);
        activities.Add(c1);
        Cycling c2 = new Cycling(60, 40);
        activities.Add(c2);

        Swimming s1 = new Swimming(20, 10);
        activities.Add(s1);
        Swimming s2 = new Swimming(30, 30);
        activities.Add(s2);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }

    }
}