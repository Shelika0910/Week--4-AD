using System;

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter marks obtained: ");
            int.TryParse(Console.ReadLine(), out int marks);

            Console.Write("Enter total marks: ");
            int.TryParse(Console.ReadLine(), out int total);

            // BREAKPOINT 1 → Set here

            double percentage = (double)marks / total * 100;  // FIXED

            // BREAKPOINT 2 → Set here

            Console.WriteLine("Percentage: " + percentage);

            Console.ReadLine();
        }
    }
}
