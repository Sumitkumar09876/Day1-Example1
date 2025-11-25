using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    //access modifiers
    public class EmployeeCl
    {
        //public void Print(string name)
        //{
        //    Console.WriteLine(name);
        //}
        //static void Main(string[] args)
        //{
        //    OOPs op = new OOPs();
        //    op.Print("Sumit Kumar");
        //}

        int empid;
        string empname;
        string empaddress;
        int age;
        int empsalary;

        public int EmpID
        {
            get { return empid; }
            set { empid = value; }
        }
        public string EmpName
        {
            get { return empname; }
            set { empname = value; }
        }
        public string EmpAddress
        {
            get { return empaddress; }
            set { empaddress = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public int EmpSalary
        {
            get { return empsalary; }
            set { empsalary = value; }
        }
    }
}
