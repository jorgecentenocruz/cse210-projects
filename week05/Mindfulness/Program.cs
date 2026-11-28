using System;

class Program
{
    static int totalActivities = 0;

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflecting Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            Console.Write("\nSelect a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    new BreathingActivity().Run();
                    totalActivities++;
                    break;

                case "2":
                    new ReflectingActivity().Run();
                    totalActivities++;
                    break;

                case "3":
                    new ListingActivity().Run();
                    totalActivities++;
                    break;

                case "4":
                    running = false;
                    break;
            }
        }

        Console.WriteLine($"\nYou completed {totalActivities} activities this session.");

        /*
         * EXCEEDING REQUIREMENTS:
         * Tracks how many activities were completed during the session.
         */
    }
}