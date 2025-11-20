using System;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo demo = new ParameterDemo();

            // --- Call Increase(ref) ---
            int value = 20;
            demo.Increase(ref value);
            Console.WriteLine("Value after Increase: " + value);

            // --- Call GetFullName(out) ---
            string fullName;
            demo.GetFullName(out fullName);
            Console.WriteLine("Full Name: " + fullName);

            // --- Call SumAll(params) ---
            int total = demo.SumAll(5, 10, 15, 20);
            Console.WriteLine("Sum of all numbers: " + total);

            Console.ReadLine();
        }
    }
}
