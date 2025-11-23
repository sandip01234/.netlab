using System;

// Delegate declaration
delegate int AddDelegate(int a, int b);

class DelegateAdd
{
    // Method that matches the delegate signature
    public static int Add(int x, int y) => x + y;

    // Entry method to run the delegate example
    public static void Run()
    {
        // Assign the Add method to the delegate
        AddDelegate add = Add;

        // Take two numbers from the user
        Console.Write("Enter first number: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int num2 = int.Parse(Console.ReadLine());

        // Call the delegate and print the sum
        Console.WriteLine("Sum: " + add(num1, num2));
        Console.ReadLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        DelegateAdd.Run();   // Calling the Run() method
    }
}
