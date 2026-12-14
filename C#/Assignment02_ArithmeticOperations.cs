using System;

namespace Assignment02
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.Write("Enter the value of a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the value of b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Addition is: " + (a + b));
            Console.WriteLine("Subtraction is: " + (a - b));
            Console.WriteLine("Multiplication is: " + (a * b));

            if (b == 0)
            {
                Console.WriteLine("Division is undefined because the divisor is zero.");
                Console.WriteLine("Remainder is undefined because the divisor is zero.");
            }
            else
            {
                Console.WriteLine("Division is: " + (a / b));
                Console.WriteLine("Remainder is: " + (a % b));
            }
        }
    }
}
