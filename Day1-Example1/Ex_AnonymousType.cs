using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Ex_AnonymousType
    {
        public static void Main(string[] args)
        {

            //List<MyNewCls> c1 = new List<MyNewCls>
            //{
            //    new MyNewCls{empid=1,empname="David",empsalary=9000},
            //    new MyNewCls{empid=2,empname="Eric",empsalary=10000},
            //    new MyNewCls{empid=3,empname="James",empsalary=11000},
            //    new MyNewCls{empid=4,empname="Chris",empsalary=12000},
            //    new MyNewCls{empid=5,empname="Jayson",empsalary=15000}
            //};
            var student = new { ID = 1, Name = "Ramesh", Address = "IND" };
            Console.WriteLine(student.ID);
            Console.WriteLine(student.Address);

            var employee = new
            {
                empid = 1002,
                empname = "Eric",
                empaddress = new { City = "NY", State = "NG", Country = "USA" }

            };
            var students1 = new[] {
                new { Id = 1, FirstName = "Joe", Address = "USA" },
                new { Id = 2, FirstName = "Eric", Address = "UK" },
                new { Id = 3, FirstName = "Jack", Address = "USA" }
            };


            var studentList = new[]
            {
                new { StudentID = 1, StudentName = "Joe" },
                new { StudentID = 2, StudentName = "Eric" },
                new { StudentID = 3, StudentName = "Jack" }
            };


            var students = from s in studentList
                           select new
                           { Id = s.StudentID, Name = s.StudentName };

        }
    }
}
