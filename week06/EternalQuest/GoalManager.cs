using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void DisplayPlayerInfo()
    {
        int level = (_score / 1000) + 1;

        string title;

        if (level == 1)
            title = "Novice";
        else if (level == 2)
            title = "Disciple";
        else if (level == 3)
            title = "Warrior";
        else if (level == 4)
            title = "Master";
        else
            title = "Eternal Champion";

        Console.WriteLine($"\nYou have {_score} points.");
        Console.WriteLine($"Level: {level} ({title})\n");
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");

        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");

        int choice = int.Parse(Console.ReadLine());

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                _goals.Add(
                    new SimpleGoal(
                        name,
                        description,
                        points));
                break;

            case 2:
                _goals.Add(
                    new EternalGoal(
                        name,
                        description,
                        points));
                break;

            case 3:

                Console.Write(
                    "How many times does this goal need to be accomplished for a bonus? ");

                int target = int.Parse(Console.ReadLine());

                Console.Write(
                    "What is the bonus for accomplishing it that many times? ");

                int bonus = int.Parse(Console.ReadLine());

                _goals.Add(
                    new ChecklistGoal(
                        name,
                        description,
                        points,
                        bonus,
                        target));

                break;
        }
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetName()}");
        }

        Console.Write(
            "Which goal did you accomplish? ");

        int index = int.Parse(Console.ReadLine()) - 1;

        int earnedPoints = _goals[index].RecordEvent();

        _score += earnedPoints;

        Console.WriteLine(
            $"Congratulations! You have earned {earnedPoints} points!");

        Console.WriteLine(
            $"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write(
            "What is the filename for the goal file? ");

        string fileName = Console.ReadLine();

        using (StreamWriter output =
               new StreamWriter(fileName))
        {
            output.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                output.WriteLine(
                    goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved successfully.");
    }

    public void LoadGoals()
    {
        Console.Write(
            "What is the filename for the goal file? ");

        string fileName = Console.ReadLine();

        if (!File.Exists(fileName))
        {
            Console.WriteLine("File not found.");
            return;
        }

        _goals.Clear();

        string[] lines = File.ReadAllLines(fileName);

        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] typeSplit = lines[i].Split(':');

            string type = typeSplit[0];

            string[] data = typeSplit[1].Split(',');

            if (type == "SimpleGoal")
            {
                _goals.Add(
                    new SimpleGoal(
                        data[0],
                        data[1],
                        int.Parse(data[2]),
                        bool.Parse(data[3])));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(
                    new EternalGoal(
                        data[0],
                        data[1],
                        int.Parse(data[2])));
            }
            else if (type == "ChecklistGoal")
            {
                _goals.Add(
                    new ChecklistGoal(
                        data[0],
                        data[1],
                        int.Parse(data[2]),
                        int.Parse(data[3]),
                        int.Parse(data[4]),
                        int.Parse(data[5])));
            }
        }

        Console.WriteLine("Goals loaded successfully.");
    }
}