using System;

namespace Assignment06
{
    internal class Employee
    {
        public virtual void CalculateSalary()
        {
            Console.WriteLine("Employee Salary: Rs. 30000");
        }
    }

    internal class Manager : Employee
    {
        public override void CalculateSalary()
        {
            Console.WriteLine("Manager Salary: Rs. 50000");
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            Employee employee = new Employee();
            employee.CalculateSalary();

            Employee manager = new Manager();
            manager.CalculateSalary();
        }
    }
}
