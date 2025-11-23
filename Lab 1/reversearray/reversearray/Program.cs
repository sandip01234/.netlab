using System;

class ReverseInput
{
    static void Main()
    {
        Console.Write("Enter a string or number: ");
        string input = Console.ReadLine();

        // Convert entire input to a char array
        char[] arr = input.ToCharArray();

        // Reverse the character array
        Array.Reverse(arr);

        // Create reversed string
        string reversed = new string(arr);

        Console.WriteLine("\nOriginal:");
        Console.WriteLine(input);

        Console.WriteLine("Reversed:");
        Console.WriteLine(reversed);

        Console.ReadLine();
    }
}
