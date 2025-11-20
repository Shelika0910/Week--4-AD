using System;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create two Student objects
            Student s1 = new Student();
            Student s2 = new Student();

            // Assign instance field values for object 1
            s1.name = "Shelika";
            s1.age = 19;
            s1.course = "Computing";

            // Assign instance field values for object 2
            s2.name = "kusum";
            s2.age = 20;
            s2.course = "Networking";

            // Display student 1
            Console.WriteLine("---- Student 1 ----");
            Console.WriteLine("Name: " + s1.name);
            Console.WriteLine("Age: " + s1.age);
            Console.WriteLine("Course: " + s1.course);

            // Display student 2
            Console.WriteLine("\n---- Student 2 ----");
            Console.WriteLine("Name: " + s2.name);
            Console.WriteLine("Age: " + s2.age);
            Console.WriteLine("Course: " + s2.course);

            // Display static field
            Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);

            // Keep console open
            Console.ReadLine();
        }
    }
}
