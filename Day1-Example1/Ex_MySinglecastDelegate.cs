using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public delegate int AddDelMe(int x, int y, int z);
    public class Ex_MySinglecastDelegate
    {
        public int AddMe(int x,int y,int z)
        {
            return x + y + z;
        }
        public int MultipleMe(int x,int y,int z)
        {
            return x * y * z;
        }
        public static int DivideMe(int x,int y,int z)
        {
            return x / y / z;
        }
    }
    public class Ex_MysingleDelegate_Main
    {
        public static void Main()
        {
            Ex_MySinglecastDelegate esg = new Ex_MySinglecastDelegate();
            AddDelMe del1 = new AddDelMe(esg.AddMe);
            AddDelMe del2 = new AddDelMe(esg.MultipleMe);
            AddDelMe del3 = new AddDelMe(Ex_MySinglecastDelegate.DivideMe);
            int result = del1(5, 4, 3);
            int result1 = del2(5, 4, 3);
            int result2 = del3(5, 4, 3);
            Console.WriteLine($"Addition:{result}");
            Console.WriteLine($"Multiplicaton:{result1}");
            Console.WriteLine($"Divide:{result2}");
        }
    }
}
