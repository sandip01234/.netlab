using System;
using System.Linq;

namespace DatabaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new DatabaseFirstDBEntities()) // Your EF context
            {
                // 1️⃣ Display all students
                DisplayAllStudents(db);

                // 2️⃣ Display students older than 18
                DisplayStudentsAboveAge(db, 18);

                // 3️⃣ Display students ordered by name
                DisplayStudentsOrderedByName(db);

                // 4️⃣ Display total number of students
                DisplayStudentCount(db);

                // 5️⃣ Display average age of students
                DisplayAverageAge(db);

                Console.ReadLine();
            }
        }

        // === Display all students ===
        static void DisplayAllStudents(DatabaseFirstDBEntities db)
        {
            Console.WriteLine("\n=== All Students ===");
            var students = db.Students.ToList();
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.StudentId}, Name: {s.Name}, Age: {s.Age}");
            }
        }

        // === Display students older than a certain age ===
        static void DisplayStudentsAboveAge(DatabaseFirstDBEntities db, int age)
        {
            Console.WriteLine($"\n=== Students older than {age} ===");
            var students = db.Students.Where(s => s.Age > age).ToList();
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.StudentId}, Name: {s.Name}, Age: {s.Age}");
            }
        }

        // === Display students ordered by name ===
        static void DisplayStudentsOrderedByName(DatabaseFirstDBEntities db)
        {
            Console.WriteLine("\n=== Students Ordered by Name ===");
            var students = db.Students.OrderBy(s => s.Name).ToList();
            foreach (var s in students)
            {
                Console.WriteLine($"ID: {s.StudentId}, Name: {s.Name}, Age: {s.Age}");
            }
        }

        // === Display total number of students ===
        static void DisplayStudentCount(DatabaseFirstDBEntities db)
        {
            int count = db.Students.Count();
            Console.WriteLine($"\nTotal number of students: {count}");
        }

        // === Display average age of students ===
        static void DisplayAverageAge(DatabaseFirstDBEntities db)
        {
            double avgAge = db.Students.Average(s => s.Age);
            Console.WriteLine($"\nAverage age of students: {avgAge:F2}");
        }
    }
}
