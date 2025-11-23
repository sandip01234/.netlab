using System;
using System.Linq;

namespace Utilities
{
    public class CharFrequencyLINQ
    {
        public static void Run()
        {
            // Get string from user
            Console.WriteLine("Enter a string:");
            string input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("No input provided.");
            }
            else
            {
                // Count each character using LINQ
                var frequency = input.GroupBy(c => c)
                                    .Select(group => new { Character = group.Key, Count = group.Count() })
                                    .OrderBy(x => x.Character);

                // Show character counts
                Console.WriteLine("\nCharacter counts:");
                foreach (var item in frequency)
                {
                    Console.WriteLine($"Character '{item.Character}' appears {item.Count} times");
                }
            }

            Console.ReadLine(); // Keep console open
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CharFrequencyLINQ.Run(); // Call the Run method
        }
    }
}
