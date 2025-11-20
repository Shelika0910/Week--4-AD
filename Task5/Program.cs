using System;

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // -------- ENUM PART --------
            Console.Write("Enter a day (Example: Sunday): ");
            string inputDay = Console.ReadLine();

            string day = inputDay.Trim().ToLower();

            DayType type;

            // Weekend if Friday or Saturday
            if (day == "friday" || day == "saturday")
            {
                type = DayType.Weekend;
            }
            else
            {
                type = DayType.Weekday;
            }

            Console.WriteLine("It is: " + type);
            Console.WriteLine("----------------------------------");

            // -------- RECORD PART --------

            // Create first Book object
            Book b1 = new Book("C# Basics", "John Doe", 799.50);

            // Create second book using WITH expression
            Book b2 = b1 with { title = "Advanced C#", price = 999.99 };

            // Print first book
            Console.WriteLine("First Book:");
            Console.WriteLine($"Title: {b1.title}, Author: {b1.author}, Price: {b1.price}");

            Console.WriteLine("----------------------------------");

            // Deconstruct second book
            var (title, author, price) = b2;

            Console.WriteLine("Second Book (Deconstructed):");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");

            Console.ReadLine();
        }
    }
}
