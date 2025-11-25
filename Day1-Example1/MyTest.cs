using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Day1_Example1.MyTest;

namespace Day1_Example1
{
    public class MyTest
    {
        public delegate int Calculator(int x, int y);
        public class MathOperations
        {
            public static int Add(int a,int b)
            {
                return a + b;
            }
            public static int Multi(int a,int b)
            {
                return a * b;
            }
        }
    }
    public static class MyTest_Main
    {
        public static void Main()
        {
            Calculator CalDelegate = MathOperations.Add;
            int result = CalDelegate(5,10);
            Console.WriteLine("Addition: {0}", result);
            CalDelegate = MathOperations.Multi;
            result = CalDelegate(5, 10);
            Console.WriteLine("Multiplication: {0}", result);

        }
    }
}
