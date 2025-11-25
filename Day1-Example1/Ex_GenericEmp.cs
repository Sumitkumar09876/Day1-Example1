using System;
using System.Collections.Generic;

namespace Day1_Example1
{
    public class Ex_GenericEmp<T>
    {
        public void TestData(T t1, T t2)
        {
            T temp = t1;
            t1 = t2;
            t2 = temp;
            Console.WriteLine($"{t1} {t2}");
        }
    }
    public class Ex_NormalClass
    {
        public void NewTestData<T>(T t1, T t2)
        {
            T temp = t1;
            t1 = t2;
            t2 = temp;
            Console.WriteLine($"{t1} {t2}");
        }
    }

    public class Ex_GenericEmp
    {
        public static void Main(string[] args)
        {
            Ex_GenericEmp<int> eg = new Ex_GenericEmp<int>();
            eg.TestData(3, 4);

            MyNewCls t1 = new MyNewCls();
            MyNewCls t2 = new MyNewCls();
            Ex_GenericEmp<MyNewCls> e3 = new Ex_GenericEmp<MyNewCls>();
            e3.TestData(t1, t2);

            Ex_NormalClass n1 = new Ex_NormalClass();
            n1.NewTestData<int>(90, 90);
            n1.NewTestData<MyNewCls>(t1, t2);

            List<string> s1 = new List<string> { "Rajesh", "Eric", "Jessy", "Jay" };

            foreach (var f1 in s1)
            {
                Console.WriteLine("Result of List<> is {0}", f1);
            }

            //List<string> s1 = new List<string>();
            //s1.Add("Rajesh");
            //s1.Add("Eric");
            //s1.Add("Jessy");
            //s1.Add("Jay");

            List<MyNewCls> c1 = new List<MyNewCls>
            {
                new MyNewCls{empid=1,empname="David",empsalary=9000},
                new MyNewCls{empid=2,empname="Eric",empsalary=10000},
                new MyNewCls{empid=3,empname="James",empsalary=11000},
                new MyNewCls{empid=4,empname="Chris",empsalary=12000},
                new MyNewCls{empid=5,empname="Jayson",empsalary=15000}
            };

            foreach (var f5 in c1)
            {
                Console.WriteLine("Result of List<MyNewCls> is {0},{1},{2}",
                    f5.empid, f5.empname, f5.empsalary);
            }
            Console.ReadLine();

            IEnumerator<MyNewCls> c5 = c1.GetEnumerator();
            while (c5.MoveNext())
            {
                Console.WriteLine("Result is {0},{1},{2}",
                    c5.Current.empid, c5.Current.empname, c5.Current.empsalary);
            }
            Console.ReadLine();

            Ex_ArrayList list = new Ex_ArrayList();
            list.Ex_SortedList();
            Console.ReadLine();
        }
    }

    
}
