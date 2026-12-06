//
// Author: Geoffrey McIntyre
// 
// Week 6 Eternal Quest Project
//
// Extensions:
//  1) If the user requests to list his/her goals, but there are 
//     none, a suitable msg is displayed
//  2) If the user enters a non-existent file name to load from,
//     a suitable msg is displayed
//  3) When the user requests to save the file, the pgm does
//     not ask the user for a file name; it's remembered from
//     when the user loaded from the file. This, of course, assume 
//     user previously loaded from a file

using System;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello World! This is the EternalQuest Project.");

        //blank line
        //You have 0 points
        //blank line
        //Menu Options:
        //  1. Create New Goal
        //  2. List Goals
        //  3. Save Goals
        //  4. Load Goals
        //  5. Record Event
        //  6. Quit
        //Select a choice from the menu:
        // [ "1" is selected]
        //The types of Goals are:
        //  1. Simple Goal
        //  2. Eternal Goal
        //  3. Checklist Goal
        //Which type of goal would you like to create?
        // ["1" is selected]
        //What is the name of your goal? [user enters something]
        //What is a short description of your goal? [give a talk]
        //What is the amount of points associated with this goal? [Speak in Sacrament meeting when asked]
        //[Main menu is displayed again]
        // ["2" is entered]
        //1. [ ] Give a talk (Speak in Sacrament meeting when asked)
        //[Main menu is displayed again]
        // [Create New Goal is selected, then "2" Eternal Goal is selected]
        //What is the name of your goal? Scripture study
        //What is a short description of your goal? Study for at least 10 minutes
        //What is the amount of points associated with this goal? 50 (implied: 50 points every time this is done)
        //[Main menu, list goals]
        //1. [ ] Give a talk (Speak in Sacrament meeting when asked)
        //2. [ ] Scripture study (Study for at least 10 minutes)
        //[Main menu, create a goal, Checklist goal]
        //What is the name of your goal? Attend the temple
        //What is a short description of your goal? Attend and perform any ordinance
        //What is the amount of points associated with this goal? 50 (implied: every time goes to the temple)
        //How many times does this goal need to be accomplished for a bonus? 3
        //What is the bonus for accomplishing it that many times? 500
        //[Back to main menu and now choose List Goals]
        //1. [ ] Give a talk (Speak in Sacrament meeting when asked)
        //2. [ ] Scripture study (Study for at least 10 minutes)
        //3. [ ] Attend the temple (Attend and perform any ordinance) -- Currently completed: 0/3
        //[back to main menu, now we'll save]
        //What is the filename for the goal file? [goals.txt]
        //File layout:
        //0 [total number of points so far]
        //SimpleGoal:Give a talk,Speak in Sacrament meeting when asked,100,False
        //EternalGoal:Study the scriptures,Study for at least 10 minutes,50
        //ChecklistGoal:Attend the temple,attend and perform any ordinance,50,500,3,0  
        //Main menu option 4 - load is now chosen
        //What is the filename of the goal file? [goals.txt]
        //[main menu option 5 - Record Event is now chosen]
        //Which goal did you accomplish? 2
        //Congratulations! You have earned 50 points!
        //You now have 50 points. [Of course this would be an accumulator]
        //[Back to main menu again]
        //[Record event for #1]
        //Congratulations! You have earned 100 points!
        //You now have 150 points.
        //[main menu, select List Goals]
        //1. [X] Give a talk (Speak in Sacrament meeting when asked)
        //2. [ ] Scripture study (Study for at least 10 minutes)
        //3. [ ] Attend the temple (Attend and perform any ordinance) -- Currently completed: 0/3
        //[Record event #2 again]
        //Congratulations! You have earned 50 points!
        //You now have 200 points.
        //[record another event, #3 this time]
        //Congratulations! You have earned 50 points!
        //You now have 250 points.
        //[List Goals]
        //1. [X] Give a talk (Speak in Sacrament meeting when asked)
        //2. [ ] Scripture study (Study for at least 10 minutes)
        //3. [ ] Attend the temple (Attend and perform any ordinance) -- Currently completed: 1/3
        //The saved file looks like this now:
        //SimpleGoal:Give a talk,Speak in Sacrament meeting when asked,100,True
        //EternalGoal:Study the scriptures,Study for at least 10 minutes,50
        //ChecklistGoal:Attend the temple,attend and perform any ordinance,50,500,3,1
        //[When the temple goal is reached (after 3 recordings), the bonus is added in!] 
        //1. [X] Give a talk (Speak in Sacrament meeting when asked)
        //2. [ ] Scripture study (Study for at least 10 minutes)
        //3. [X] Attend the temple (Attend and perform any ordinance) -- Currently completed: 3/3
        ProcessUserRequests.DisplayMenu();
    }
}