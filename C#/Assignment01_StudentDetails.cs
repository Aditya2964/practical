using System;

namespace Assignment01
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Enter the Roll No. of Student: ");
            int roll = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the Name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter the Course: ");
            string course = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("------Student Detail-------");
            Console.WriteLine("Roll No: " + roll);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Course: " + course);
        }
    }
}
