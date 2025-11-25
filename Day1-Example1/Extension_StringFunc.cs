using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public static class Extension_String
    {
        //Reverse the String
        public static string reverse(this string str)
        {
            char[] store = str.ToCharArray();
            StringBuilder reverse1 = new StringBuilder();
            for(int i = store.Length-1; i >= 0; i--)
            {
                reverse1.Append(store[i]);
            }

            return reverse1.ToString();
        }

    }
    public class Extension_StringFunc
    {
        public static void Main()
        {
            string str = "Sumit";
            Console.WriteLine(Extension_String.reverse(str));
        }
    }
}
