using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Ex_GenericDelegate
    {
        public static double Add_Num1(int no1,float no2,double no3)
        {
            return no1 + no2;
        }
        public static void Add_Num2(int no1,float no2,double no3)
        {
            Console.WriteLine("Action Delegate");
            Console.WriteLine(no1+no2);
        }
        public static bool CheckLength(string name)
        {
            if (name.Length > 15)
            {
                return true;
            }
            return false;
        }
        public class Ex_GenericDelegate_Main
        {
            public static void Main(string[] args)
            {
                Func<int, float, double, double> obj1 = new Func<int, float, double, double>(Ex_GenericDelegate.Add_Num1);
                double result = obj1.Invoke(10, 20,30);
                Console.WriteLine($"Func Delegate:{result}");
                Action<int, float, double> obj2 = new Action<int, float, double>(Ex_GenericDelegate.Add_Num2);
                obj2.Invoke(10, 20, 30);
                Predicate<string> obj3 = new Predicate<string>(Ex_GenericDelegate.CheckLength);
                bool result1 = obj3.Invoke("Rajesh");
                Console.WriteLine($"Result:{result1.ToString()}");
            }
        }
    }
}
