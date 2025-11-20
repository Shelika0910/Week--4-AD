using System;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            // Call PrintWelcome()
            calc.PrintWelcome();

            // Call Add()
            int sum = calc.Add(10, 20);
            Console.WriteLine("Addition Result: " + sum);

            // Call Multiply() with both parameters
            int mul1 = calc.Multiply(5, 4);
            Console.WriteLine("Multiplication Result (5 * 4): " + mul1);

            // Call Multiply() with optional parameter
            int mul2 = calc.Multiply(7); // num2 defaults to 1
            Console.WriteLine("Multiplication Result (7 * default 1): " + mul2);

            Console.ReadLine(); // Keep console open
        }
    }
}
