using System;

namespace Assignment03
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            int total = 0;
            for (int subject = 1; subject <= 5; subject++)
            {
                Console.Write("Enter the marks of Subject " + subject + ": ");
                total += Convert.ToInt32(Console.ReadLine());
            }

            double percentage = total / 5.0;
            Console.WriteLine("Total is: " + total);
            Console.WriteLine("Percentage is: " + percentage);

            if (percentage >= 75)
            {
                Console.WriteLine("Grade: A");
            }
            else if (percentage > 60)
            {
                Console.WriteLine("Grade: B");
            }
            else if (percentage > 50)
            {
                Console.WriteLine("Grade: C");
            }
            else if (percentage > 40)
            {
                Console.WriteLine("Grade: D");
            }
            else
            {
                Console.WriteLine("Grade: F (Fail)");
            }
        }
    }
}
