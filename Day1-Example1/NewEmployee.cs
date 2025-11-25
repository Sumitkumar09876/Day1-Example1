using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class NewEmployee
    {
        EmployeeCl ecl;

        //Constructor should be used but not necessary
        //public NewEmployee()
        //{
        //    op = new OOPs();

        //}
        public void ShowData()
        {
            ecl = new EmployeeCl();
            Console.WriteLine("Enter Employee ID");
            ecl.EmpID = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Employee Name");
            ecl.EmpName = Console.ReadLine();
            Console.WriteLine("Enter the Employee Address");
            ecl.EmpAddress = Console.ReadLine();
            Console.WriteLine("Enter the Employee Age");
            ecl.Age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the Employee Salary");
            int sal = Convert.ToInt32(Console.ReadLine());
            ecl.EmpSalary = sal;
        }
        public void Display()
        {
            Console.WriteLine("Result {0},{1},{2},{3}",
                ecl.EmpID,ecl.EmpName,ecl.EmpAddress,ecl.Age,ecl.EmpSalary);
        }
        static void Main(string[] args)
        {
            NewEmployee nemp = new NewEmployee();
            nemp.ShowData();
            nemp.Display();

        }
    }
}
