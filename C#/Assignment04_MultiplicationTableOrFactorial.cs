using System;

namespace Assignment04
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("1. Multiplication Table");
            Console.WriteLine("2. Factorial");
            Console.Write("Enter your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter a non-negative number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number < 0)
            {
                Console.WriteLine("Please enter a non-negative number.");
                return;
            }

            if (choice == 1)
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine(number + " x " + i + " = " + number * i);
                }
            }
            else if (choice == 2)
            {
                long factorial = 1;
                for (int i = 1; i <= number; i++)
                {
                    factorial *= i;
                }

                Console.WriteLine("Factorial is: " + factorial);
            }
            else
            {
                Console.WriteLine("Invalid Choice");
            }
        }
    }
}
