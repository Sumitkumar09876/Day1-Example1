using System;

namespace Day1_Example1
{
    internal class StringBase
    {
        static void Main(string[] args)
        {
            //string name = "Sumit kumar";
            //Console.WriteLine(name);
            //Console.WriteLine(name.Length);
            //Console.WriteLine(name.ToUpper());
            //Console.WriteLine(name.ToLower());
            //Console.WriteLine(name.IndexOf('u'));
            //Console.WriteLine(name.LastIndexOf('u'));
            //Console.WriteLine(name.Substring(3, 5));
            //Console.WriteLine(name.Substring(5));

            //Task 1:Display all letters excluding first letter
            string name = "Sumit Kumar";
            int store = name.Length-1;
            Console.WriteLine(name.Substring(1,store));

            //Task 2:Display all letters excluding last letter
            Console.WriteLine(name.Substring(0,store));

            //Task 3:Display first name in full name and last name in full name
            string first = name.Substring(0, 5);
            string temp = name;
            name = first;
            Console.WriteLine(name);

            string last = temp.Substring(6);
            name = last;
            Console.WriteLine(name);

            //Task 4:Display initals from full name
            string initals = first.Substring(0,1)+last.Substring(0,1);
            Console.WriteLine(initals);


        }
    }
}