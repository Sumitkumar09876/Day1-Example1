using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Ex_AnonymousMethod
    {
        public delegate string getDelegate(string name);
        public static void Main(string[] args)
        {
            getDelegate gd = delegate (string name)
            {
                return $"Hello @ {name} Welcome to Dotnet Tutorials";
            };
            string result = gd.Invoke("Sumit");
            Console.WriteLine(result);
        }
    }
}
