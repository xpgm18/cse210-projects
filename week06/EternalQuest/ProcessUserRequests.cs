//
// Author: Geoffrey McIntyre
// Week 6 Eternal Quest project
//
using System;
using System.Collections.Generic;
using System.IO;
public class ProcessUserRequests
{
    private static int _score;
    private static List<Goal> _goals = new List<Goal>();
    private static string menuChoice = "0";
    private static string goalChoice = "0";
    private static int recordEventChoice = 0;
    private static string filename;
    public static void DisplayMenu()
    {
        // Console.Clear();
        Console.WriteLine("Welcome to the Eternal Quest goal setting program");
        while (menuChoice != "6")
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            menuChoice = Console.ReadLine();
            if (menuChoice == "6")
                return;
            if (menuChoice == "1")
                CreateGoal();
            if (menuChoice == "2")
                ListGoalDetails();
            if (menuChoice == "3")
                SaveFile();
            if (menuChoice == "4")
                LoadFile();
            if (menuChoice == "5")
                RecordEvent();
        }
    }
    // public void DisplayUserInfo()
    // {
    //     // NOT USED
    // }
    public static void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        // Lists the names of each of the goals. (goalName) 
        int n = 1;

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{n}. {goal.GetShortName()}");
            n++;
        }
    }
    public static void ListGoalDetails()
    {
        // Lists the details of each goal (including the checkbox of whether it is complete).
        Console.WriteLine();

        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't currently have any goals, or you have goals on file but you did not yet load them.");
            //   Console.Write("Press enter to continue");
            //   Console.ReadLine();
            return;
        }
        int n = 1;

        foreach (Goal goal in _goals)
        {
            Console.WriteLine($"{n}. {goal.GenerateDetailLine()}");
            n++;
        }
    }
    public static void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        goalChoice = Console.ReadLine();

        if (goalChoice == "1")      // Simple Goal
        {
            (string goalName, string desc, int points) = AskQuestions();

            SimpleGoal simpleGoal = new SimpleGoal(goalName, desc, points);
            _goals.Add(simpleGoal);
        }
        if (goalChoice == "2")      // Eternal Goal
        {
            (string goalName, string desc, int points) = AskQuestions();

            EternalGoal eternalGoal = new EternalGoal(goalName, desc, points);
            _goals.Add(eternalGoal);
        }
        if (goalChoice == "3")      // Check List Goal
        {
            int bonus;
            int target;
            (string goalName, string desc, int points) = AskQuestions();

            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            bonus = int.Parse(Console.ReadLine());

            ChecklistGoal checklistGoal = new ChecklistGoal(goalName, desc, points, target, bonus);
            _goals.Add(checklistGoal);
        }
    }
    public static (string goalName, string desc, int points) AskQuestions()
    {
        string goalName;
        string desc;
        int points;
        Console.Write("What is the name of your goal? ");
        goalName = Console.ReadLine();

        Console.Write("What is a short description of your goal? ");
        desc = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        points = int.Parse(Console.ReadLine());

        return (goalName, desc, points);
    }
    public static void RecordEvent()
    {
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        recordEventChoice = int.Parse(Console.ReadLine());

        Goal selectedGoal = _goals[recordEventChoice - 1];
        int pointsEarned = selectedGoal.RecordEvent();

        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
        Console.WriteLine($"You now have {_score} points.");
    }
    public static void SaveFile()
    {
        if (filename == null)
        {
            Console.Write("Enter the name of your goals file: ");
            filename = Console.ReadLine();
        }
        Console.WriteLine($"Saving to {filename}");
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            // Write out the score ...
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GenerateOutputRecord());
            }
        }
    }
    public static void LoadFile()
    {
        if (filename == null)
        {
            Console.Write("Enter the name of your goals file: ");
            filename = Console.ReadLine();
            if (!File.Exists(filename))
            {
                Console.WriteLine("Sorry, the file name you entered Does not exist. Please try again");
                filename = null;
                return;
            }
        }
        Console.WriteLine($"Loading from {filename}");
        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();                     // Initialize the list
        _score = int.Parse(lines[0]);       // The first line is just one field, the score

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(':', 2);

            string goalType = parts[0];
            string[] goalData = parts[1].Split(',');

            string name = goalData[0];
            string desc = goalData[1];
            int points = int.Parse(goalData[2]);

            if (goalType == "SimpleGoal")
            {
                bool isComplete = bool.Parse(goalData[3]);

                SimpleGoal goal = new SimpleGoal(name, desc, points);
                goal.SetComplete(isComplete); // Add this method to SimpleGoal.
                _goals.Add(goal);
            }
            else if (goalType == "EternalGoal")
            {
                EternalGoal goal = new EternalGoal(name, desc, points);
                _goals.Add(goal);
            }   
            else if (goalType == "ChecklistGoal")
            {
                int target          = int.Parse(goalData[3]);
                int bonus           = int.Parse(goalData[4]);
                int amountCompleted = int.Parse(goalData[5]);

                ChecklistGoal goal =
                    new ChecklistGoal(name, desc, points, target, bonus);

                goal.SetAmountCompleted(amountCompleted);
                _goals.Add(goal);
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goal(s) from {filename}.");
        return;
    }
}