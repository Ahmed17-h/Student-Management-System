using System;
using System.Collections.Generic;

namespace StudentManagement
{
    public class Student : Person
    {
        public int ID { get; set; }
        private List<int> Grades { get; set; }

        public Student(int id, string name, int age) : base(name, age)
        {
            ID = id;
            Grades = new List<int>();
        }

        public void AddGrade(int grade)
        {
            Grades.Add(grade);
        }

        public double GetAverage()
        {
            if (Grades.Count == 0) return 0;
            double sum = 0;
            foreach (var g in Grades)
                sum += g;
            return sum / Grades.Count;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"ID: {ID}, Average Grade: {GetAverage():F2}");
        }

        public string ToFileFormat()
        {
            return $"{ID},{Name},{Age},{string.Join(";", Grades)}";
        }

        public static Student FromFileFormat(string line)
        {
            var parts = line.Split(',');
            int id = int.Parse(parts[0]);
            string name = parts[1];
            int age = int.Parse(parts[2]);
            var student = new Student(id, name, age);

            if (parts.Length > 3 && parts[3].Length > 0)
            {
                var grades = parts[3].Split(';');
                foreach (var g in grades)
                    student.AddGrade(int.Parse(g));
            }
            return student;
        }
    }
}
