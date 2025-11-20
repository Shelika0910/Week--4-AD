using System;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Object using default constructor
            Player p1 = new Player();
            p1.playerName = "Unknown";
            p1.level = 0;
            p1.health = 0;

            Console.WriteLine("\n--- Player 1 Details ---");
            Console.WriteLine("Name: " + p1.playerName);
            Console.WriteLine("Level: " + p1.level);
            Console.WriteLine("Health: " + p1.health);

            // Object using parameterized constructor
            Player p2 = new Player("Shelika", 5, 100);

            Console.WriteLine("\n--- Player 2 Details ---");
            Console.WriteLine("Name: " + p2.playerName);
            Console.WriteLine("Level: " + p2.level);
            Console.WriteLine("Health: " + p2.health);

            Console.ReadLine();
        }
    }
}
