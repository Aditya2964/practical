using System;

namespace Assignment08
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter the first number: ");
                int a = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter the second number: ");
                int b = Convert.ToInt32(Console.ReadLine());

                int result = a / b;
                Console.WriteLine("Result: " + result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numeric values.");
            }
            finally
            {
                Console.WriteLine("Division operation completed.");
            }
        }
    }
}
