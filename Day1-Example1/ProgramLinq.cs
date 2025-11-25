using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class RoleManager
    {
        public int RoleId { get; set; }  //1,2
        public string RoleName { get; set; }  //Admin & User

        public int userid { get; set; }
    }
    public class UserLogin
    {
        public int userid { get; set; } // 001,002,003,004
        public string username { get; set; } // user1,user2,user3,user3,user5,
                                             // useradmin01,useradmin02
        public string password { get; set; }
        public string email { get; set; }
        //public int RoleId { get; set; }
    }
    //Practice
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Customer { get; set; }
    }

    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
    public class ProgramLinq
    {
        public static void Main(string[] args)
        {
            List<DepartmentListCls> deptlist = new List<DepartmentListCls>()
            {
                new DepartmentListCls { DeptID = 101, DeptName = "IT", DeptLocation = "USA" },
                new DepartmentListCls { DeptID = 102, DeptName = "Admin", DeptLocation = "IND" },
                new DepartmentListCls { DeptID = 103, DeptName = "Sales", DeptLocation = "UK" },
                new DepartmentListCls { DeptID = 104, DeptName = "Operations", DeptLocation = "USA" },
                new DepartmentListCls { DeptID = 105, DeptName = "Accounts", DeptLocation = "Germany" }
            };
            List<EmployeeListCls> emplist = new List<EmployeeListCls>()
            {
                new EmployeeListCls{EmpID=1,EmpName="David",EmpDesignation="PL",EmpSalary=9000,DeptID=101 },
                new EmployeeListCls{EmpID=2,EmpName="Eric",EmpDesignation="AT",EmpSalary=10000,DeptID=102 },
                new EmployeeListCls{EmpID=3,EmpName="James",EmpDesignation="A",EmpSalary=11000,DeptID=102 },
                new EmployeeListCls{EmpID=4,EmpName="Chris",EmpDesignation="VP",EmpSalary=12000,DeptID=101 },
                new EmployeeListCls{EmpID=6,EmpName="Jameson",EmpDesignation="SVP",EmpSalary=35000,DeptID=103 },
                new EmployeeListCls{EmpID=7,EmpName="Jammy",EmpDesignation="SV",EmpSalary=25000,DeptID=105 }
            };
            //Linq to collection Example
            //Q1) How to display all Employee details
            //var result = from empresult in emplist
            //             select empresult;
            //foreach(var i in result)
            //{
            //    Console.WriteLine($" Employee Details:{i.EmpID},{i.EmpName},{i.EmpSalary},{i.DeptID}");
            //}

            //IEnumerable<EmployeeListCls> result2 = from empresult1 in emplist
            //                                       select empresult1;


            /*List<EmployeeListCls> result2 = (from empresult1 in emplist
                                             select empresult1).ToList();*/

            //Q2) Display Employee details whose salary is >=12000 and <=20000
            //var result = from empresult in emplist
            //             where empresult.EmpSalary >= 12000
            //             && empresult.EmpSalary <= 20000
            //             select empresult;
            //foreach(var i in result)
            //{
            //    Console.WriteLine($"{i.EmpID},{i.EmpName},{i.EmpSalary},{i.DeptID}");
            //}

            //Q3)Display all employee who's name starts with letter J and can end with any letter
            //var result = from c in emplist
            //             where c.EmpName.StartsWith("J")
            //             select c;
            //foreach(var i in result)
            //{
            //    Console.WriteLine($"{i.EmpID},{i.EmpName},{i.EmpSalary},{i.DeptID}");
            //}

            //Q4) Display all employee who are having VP,SVP and PL as designation
            //var result = from c in emplist
            //             where c.EmpDesignation=="VP" || c.EmpDesignation=="SVP" || c.EmpDesignation=="PL"
            //             select c;
            //foreach (var i in result)
            //{
            //    Console.WriteLine($"{i.EmpName},{i.EmpName},{i.EmpDesignation},{i.EmpSalary},{i.DeptID}");
            //}

            //Q5 Display the highest paid employee
            //var result = (from empresult in emplist select empresult).Max(x => x.EmpSalary);
            //Console.WriteLine($"Highest paid Employee:{result}");

            //Q6 Using select new (Projecion Operator)
            // var result = (from emp in emplist
            //               select new EmployeeListCls
            //               {
            //                   EmpID = emp.EmpID,
            //                   EmpName = emp.EmpName,
            //                   EmpSalary = emp.EmpSalary
            //               }).ToList();
            //foreach(var i in result)
            // {
            //     Console.WriteLine($"{i.EmpID},{i.EmpName},{i.EmpSalary}");
            // }

            // var result1 = (from emp in emplist
            //                select new
            //                {
            //                    emp.EmpID,
            //                    emp.EmpName,
            //                    emp.EmpSalary
            //                }).ToList();
            // foreach (var i in result)
            // {
            //     Console.WriteLine($"{i.EmpID},{i.EmpName},{i.EmpSalary}");
            // }

            //Q7 Partitioning Operators example
            //1)Take()--
            //var result = from c in emplist.Take(4)
            //             select c;
            //var result2 = (from c2 in emplist select c2).Take(3).ToList();

            //foreach (var result1 in result)
            //{
            //    Console.WriteLine($"Result of Partitioning Operator is {result1.EmpID}," +
            //        $"{result1.EmpName},{result1.EmpSalary}");
            //}

            //2)Skip()--
            //var result = from c in emplist.Skip(3)
            //             select c;
            //var result2 = (from c2 in emplist select c2).Skip(3).ToList();

            //foreach (var result1 in result)
            //{
            //    Console.WriteLine($"Result of Partitioning Operator is {result1.EmpID}," +
            //        $"{result1.EmpName},{result1.EmpSalary}");
            //}

            //3) Orderby and Thenby
            //var result = from c in emplist
            //             orderby c.EmpID, c.EmpName, c.EmpSalary
            //             select c;
            //var result2 = (from c in emplist.OrderBy(x => x.EmpID).ThenByDescending
            //(x => x.EmpID)
            //              select c).ToList();

            //foreach (var result1 in result)
            //{
            //    Console.WriteLine($"Result of Order By is {result1.EmpID}," +
            //        $"{result1.EmpName},{result1.EmpSalary}");
            //}

            //Orderby and Thenby and Where
            //var result = (from c in emplist.Where(x => x.EmpSalary > 16000).
            //OrderBy(x => x.EmpID)
            //              select c).ToList();

            //Union--
            //var deptAnon = deptlist.Select(d => new { ID = d.DeptID, Name = d.DeptName });
            //var empAnon = emplist.Select(e => new { ID = e.EmpID, Name = e.EmpName });

            //var unionResult = deptAnon.Union(empAnon).ToList();

            //Console.WriteLine("Union of Department Names and Employee Names:");
            //foreach (var item in unionResult)
            //{
            //    Console.WriteLine($"ID: {item.ID}, Name: {item.Name}");
            //}

            //Groupby
            //var result = (from c in emplist.Where(x => x.EmpSalary > 16000).
            //GroupBy(x => x.EmpID).OrderByDescending(x => x.Key)
            //              select c).ToList();


            List<RoleManager> r1 = new List<RoleManager>()
            {
                new RoleManager {RoleId=1,RoleName="Admin"},
                new RoleManager{RoleId=2,RoleName="User"}
            };

            List<UserLogin> r2 = new List<UserLogin>()
            {
                new UserLogin{userid=001,username="user1",password="satyam@123$",email="user1@email.com"},
                new UserLogin{userid=002,username="user2",password="satyam@123$",email="user2@email.com"},
                new UserLogin{userid=003,username="user3",password="satyam@123$",email="user3@email.com"},
                new UserLogin{userid=004,username="Adminuser1",password="satyam@123$",email="adminuser1@email.com"},
                new UserLogin{userid=005,username="Adminuser2",password="satyam@123$",email="adminuser2@email.com"}
            };
            List<UserRoleMapping> ur = new List<UserRoleMapping>()
            {
                new UserRoleMapping{RoleId=1,userid=001},
                new UserRoleMapping{RoleId=2,userid=002},
                new UserRoleMapping{RoleId=2,userid=003},
                new UserRoleMapping{RoleId=2,userid=004},
                new UserRoleMapping{RoleId=1,userid=005}
            };
            //Q2.) Joins inner join (default join)
            //var result3 = (from u1 in r1
            //               join ur1 in ur on u1.RoleId equals
            //               ur1.RoleId
            //               join ur2 in r2 on ur1.userid equals ur2.userid
            //               select u1).ToList();
            //foreach (var res in result3)
            //{
            //    Console.WriteLine("Result of join is {0}",
            //        res.userid); ;
            //}

            //Q3.) how to User Quantifer operators (ANY,ALL,CONTAINS)
            //var result4 = r2.Where(x => x.username == "user1"
            //&& x.username.Contains("user1") && x.username.Contains("user2"));
            //if (!result4.Any())
            //{
            //    Console.WriteLine("Invalid login");
            //}
            //else
            //{
            //    Console.WriteLine("Valid login");
            //}
            //Console.ReadLine();


            var categories = new List<Category>
            {
                new Category { CategoryId = 1, CategoryName = "Electronics" },
                new Category { CategoryId = 2, CategoryName = "Books" },
                new Category { CategoryId = 3, CategoryName = "Clothing" }
            };
            var products = new List<Product>
            {
                new Product{ProductId=1,ProductName= "Laptop",CategoryId=1,Price=1200},
                new Product{ProductId=2,ProductName= "Smartphone",CategoryId=1,Price=800},
                new Product{ProductId=3,ProductName= "Novel",CategoryId=2,Price=20},
                new Product{ProductId=4,ProductName= "T-shirt",CategoryId=3,Price=15},
                new Product{ProductId=5,ProductName= "Headphones",CategoryId=1,Price=150}
            };
            var orders = new List<Order>
            {
                new Order{OrderId=1,OrderDate= new DateTime(2024,10,1),Customer= "Alice" },
                new Order{OrderId=2,OrderDate= new DateTime(2024,10,5),Customer= "Bob" },
                new Order{OrderId=3,OrderDate= new DateTime(2024,10,8),Customer= "Charlie"}
            };
            var orderDetails = new List<OrderDetail>{
                new OrderDetail{OrderDetailId=1,OrderId=1,ProductId=1,Quantity=1,UnitPrice=1200},
                new OrderDetail{OrderDetailId=2,OrderId=1,ProductId=5,Quantity=2,UnitPrice=150},
                new OrderDetail{OrderDetailId=3,OrderId=2,ProductId=2,Quantity=1,UnitPrice=800},
                new OrderDetail{OrderDetailId=4,OrderId=2,ProductId=3,Quantity=3,UnitPrice=20},
                new OrderDetail{OrderDetailId=5,OrderId=3,ProductId=4,Quantity=2,UnitPrice=15},
                new OrderDetail{OrderDetailId=6,OrderId=3,ProductId=3,Quantity=1,UnitPrice=20}
            };

            // 1.ListAllProductNames
            //var result = from prodresult in products
            //             select prodresult.ProductName;
            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //var result1 = products.Select(x => x.ProductName);
            //foreach (var i in result1)
            //{
            //    Console.WriteLine(i);
            //}

            // 2.ProductsMoreExpensivethan$100
            //var result = products.Where(x => x.Price > 100);
            //foreach(var i in result)
            //{
            //    Console.WriteLine($"{i.ProductName},{i.Price}");
            //}
            //var result1 = from p in products
            //              where p.Price > 100
            //              select new { p.ProductName, p.Price };
            //foreach (var i in result1)
            //{
            //    Console.WriteLine(i);
            //}

            // 3.OrdersPlacedby”Alice”
            //var result = orders.Where(x => x.Customer == "Alice");
            //foreach (var i in result)
            //{
            //    Console.WriteLine($"{i.OrderId}, {i.OrderDate}, {i.Customer}");
            //}

            // 4.All Orders with Related Order Details
            //var result = orders.Select(o => new
            //{
            //    o.OrderId,
            //    o.Customer,
            //    Details = orderDetails.Where(od => o.OrderId == od.OrderId).ToList()
            //});
            //foreach(var order in result)
            //{
            //    Console.WriteLine($"OrderId:{order.OrderId},Customer:{order.Customer}");
            //    foreach(var detail in order.Details)
            //    {
            //        Console.WriteLine($"OrderDetailId:{detail.OrderDetailId}," +
            //            $"ProductId:{detail.ProductId},Qunatity:{detail.Quantity},UnitPrice:{detail.UnitPrice}");
            //    }
            //}

            // 5.ProductNamesandTheirCategories

        }
    }
}
