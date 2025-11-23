using System;
using System.Linq;

namespace Utilities
{
    public class SquareLINQ
    {
        public static void Run()
        {
            // Ask user for the maximum number
            Console.Write("Enter the maximum number: ");
            int maxNumber;
            while (!int.TryParse(Console.ReadLine(), out maxNumber) || maxNumber <= 0)
            {
                Console.Write("Invalid input. Enter a positive integer: ");
            }

            // Generate numbers from 1 to maxNumber
            int[] numbers = Enumerable.Range(1, maxNumber).ToArray();

            // Calculate squares using LINQ
            var squares = numbers.Select(num => new { Number = num, Square = num * num });

            // Show numbers and their squares
            Console.WriteLine("\nNumber squares:");
            foreach (var item in squares)
            {
                Console.WriteLine($"Square of Number {item.Number} is {item.Square}");
            }

            Console.ReadLine(); // Keep console open
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SquareLINQ.Run(); // Call the Run method
        }
    }
}
