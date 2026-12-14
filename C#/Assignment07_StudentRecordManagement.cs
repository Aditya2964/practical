using System;
using System.Collections.Generic;

namespace Assignment07
{
    internal class Student
    {
        public int RollNo { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Marks { get; set; }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            List<Student> students = new List<Student>
            {
                new Student { RollNo = 1, Name = "Rahul", Marks = 80 },
                new Student { RollNo = 2, Name = "Priya", Marks = 90 },
                new Student { RollNo = 3, Name = "Amit", Marks = 75 }
            };

            Console.WriteLine("Student Records:");
            foreach (Student student in students)
            {
                Console.WriteLine("Roll No: " + student.RollNo);
                Console.WriteLine("Name: " + student.Name);
                Console.WriteLine("Marks: " + student.Marks);
                Console.WriteLine();
            }

            Console.Write("Enter Roll No to search: ");
            int roll = Convert.ToInt32(Console.ReadLine());
            Student? foundStudent = students.Find(student => student.RollNo == roll);

            if (foundStudent == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.WriteLine("Student Found!");
            Console.WriteLine("Name: " + foundStudent.Name);
            Console.WriteLine("Marks: " + foundStudent.Marks);
        }
    }
}
