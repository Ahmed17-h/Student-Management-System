using System;
using System.Collections.Generic;
using System.IO;

namespace StudentManagement
{
    class Program
    {
        static string filePath = "students.txt";
        static List<Student> students = new List<Student>();

        static void Main()
        {
            LoadData();

            while (true)
            {
                Console.WriteLine("\n--- Student Management System ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Show All Students");
                Console.WriteLine("3. Save & Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": ShowStudents(); break;
                    case "3": SaveData(); return;
                    default: Console.WriteLine("Invalid choice!"); break;
                }
            }
        }

        static void AddStudent()
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Student s = new Student(id, name, age);

            Console.Write("Enter number of grades: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Grade {i + 1}: ");
                s.AddGrade(int.Parse(Console.ReadLine()));
            }

            students.Add(s);
            Console.WriteLine("✅ Student added successfully!");
        }

        static void ShowStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students found!");
                return;
            }

            foreach (var s in students)
            {
                s.DisplayInfo();
                Console.WriteLine("--------------------");
            }
        }

        static void SaveData()
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (var s in students)
                    sw.WriteLine(s.ToFileFormat());
            }
            Console.WriteLine("💾 Data saved to file!");
        }

        static void LoadData()
        {
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
                students.Add(Student.FromFileFormat(line));

            Console.WriteLine("📂 Data loaded successfully!");
        }
    }
}
