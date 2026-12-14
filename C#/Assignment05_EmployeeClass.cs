using System;

namespace Assignment05
{
    internal class Employee
    {
        public int EmployeeId { get; }
        public string Name { get; }
        public double Salary { get; }

        public Employee(int id, string name, double salary)
        {
            EmployeeId = id;
            Name = name;
            Salary = salary;
        }

        public void Display()
        {
            Console.WriteLine("Employee ID: " + EmployeeId);
            Console.WriteLine("Employee Name: " + Name);
            Console.WriteLine("Employee Salary: " + Salary);
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            Employee employee = new Employee(101, "Rahul", 25000);
            employee.Display();
        }
    }
}
