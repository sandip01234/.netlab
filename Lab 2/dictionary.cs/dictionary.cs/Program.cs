using System;
using System.Collections.Generic;

class CustomerDictionary
{
    public static void Run()
    {
        Dictionary<int, string> customers = new Dictionary<int, string>();

        Console.Write("How many customers? ");
        int count;
        while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
        {
            Console.Write("Invalid number. Enter again: ");
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nCustomer {i + 1}:");

            int id;
            while (true)
            {
                Console.Write("Enter ID: ");
                if (int.TryParse(Console.ReadLine(), out id))
                {
                    if (!customers.ContainsKey(id))
                        break;
                    else
                        Console.WriteLine("ID already exists! Enter a different ID.");
                }
                else
                {
                    Console.WriteLine("Invalid input! Enter a number.");
                }
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            customers.Add(id, name);
        }

        Console.WriteLine("\nCustomers List:");
        foreach (var c in customers)
        {
            Console.WriteLine($"ID: {c.Key}, Name: {c.Value}");
        }

        Console.ReadLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        CustomerDictionary.Run();
    }
}
