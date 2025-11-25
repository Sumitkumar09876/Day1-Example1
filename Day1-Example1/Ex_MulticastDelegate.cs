using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public delegate int MultiAddDelMe(int x, int y);
    public class Ex_MulticastDelegate
    {
        public int AddMe(int x, int y)
        {
            return x + y;
        }
        public int MultiMe(int x, int y)
        {
            return x * y;
        }
        public static int DivideMe(int x, int y)
        {
            return x / y;
        }
    }
    public class Ex_MultiAddDelegate_Main
    {
        public static void Main()
        {
            Ex_MulticastDelegate emd = new Ex_MulticastDelegate();
            MultiAddDelMe mdl = new MultiAddDelMe(emd.AddMe);
            int result1 = mdl(10, 10);
            Console.WriteLine($"AddMe:{result1}");
            mdl -= new MultiAddDelMe(emd.AddMe);
            mdl += new MultiAddDelMe(emd.MultiMe);
            int result2 = mdl(10, 10);
            Console.WriteLine($"MultiMe:{result2}");
            mdl -= new MultiAddDelMe(emd.MultiMe);
            mdl += new MultiAddDelMe(Ex_MulticastDelegate.DivideMe);
            int result3 = mdl(10, 10);
            Console.WriteLine($"MultiMe:{result3}");
        }
    }
}
