using System;
using System.Linq;
using CodeFirst.Data;
using CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            // Seed data (only once)
            if (!context.Students.Any())
            {
                context.Students.AddRange(
                    new Student { Name = "Pragyan", Age = 11 },
                    new Student { Name = "Prapti", Age = 20 },
                    new Student { Name = "Priyanka", Age = 22 }
                );
                context.SaveChanges();
            }

            // Query and display students
            var students = context.Students
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .ToList();

            Console.WriteLine("ID\tName\tAge");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.Id}\t{s.Name}\t{s.Age}");
            }

            Console.WriteLine("\nDone. Press any key to exit...");
            Console.ReadKey();
        }
    }
}
