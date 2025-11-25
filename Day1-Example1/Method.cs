using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    internal class Method
    {
        //static void Wishes()
        //{
        //    int hr = DateTime.Now.Hour;
        //    if (hr < 12)
        //    {
        //        Console.WriteLine("Good Morning");
        //    }
        //    else if (hr < 16)
        //    {
        //        Console.WriteLine("Good Afternoon");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Good Evening");
        //    }
        //}
        //static void Display()
        //{
        //    Console.WriteLine("Hello Display Method");
        //}
        //static void Drawline()
        //{
        //    Console.WriteLine("============================");
        //}
        //static void Main(string[] args)
        //{
        //    Wishes();
        //    Display();
        //    Drawline();
        //}

        //Parameterised Methods
        //static void Wishes(string name)
        //{
        //    int hr = DateTime.Now.Hour;
        //    if (hr > 12)
        //    {
        //        Console.WriteLine("Good Morning");
        //    }
        //    else if (hr < 16)
        //    {
        //        Console.WriteLine("Good Afternoon");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Good Evening");
        //    }
        //    Console.WriteLine(name);
        //}
        //static void Main(string[] args)
        //{
        //    Wishes("Sumit Kumar");
        //}

        //Task 1:Generate Fibonacci(12);
        //static void fib(int num)
        //{
        //    int i = 1;
        //    int store = 0;
        //    while (i<num)
        //    {
        //        Console.WriteLine(store);
        //        store = store+i;
        //        store++;
        //        i++;
        //    }
        //}
        //static void Main(string[] args)
        //{
        //    fib(12);
        //}


        //Method Overloading
        //static void Add(int a, int b)
        //{
        //    Console.WriteLine($"Addition:{a+b}");
        //}
        //static void Add(int a,int b, int c)
        //{
        //    Console.WriteLine($"Addition:{a+b+c}");
        //}
        //static void Main(string[] args)
        //{
        //    Add(3, 4);
        //    Add(3, 4, 5);
        //}

        //Pass by reference
        //static void Square(ref int n)
        //{
        //    n = n * n;
        //}
        //static void Main(string[] args)
        //{
        //    int num = 5;
        //    Square(ref num);
        //    Console.WriteLine($"Number after Square:{num}");
        //}

        //Swapping of two numbers
        //static void Swap(ref int a, ref int b)
        //{
        //    int store = a;
        //    a = b;
        //    b = store;
        //}
        //static void Main(string[] args)
        //{
        //    int a=5, b = 10;
        //    Console.WriteLine($"Value of a before swap:{a} and Value of b before swap:{b}");

        //    Swap(ref a, ref b);
        //    Console.WriteLine($"Value of a after swap:{a} and Value of b after swap:{b}");
        //}

        //Return type Method
        //static int Add(int num1,int num2)
        //{
        //    return num1 + num2;
        //}
        //static int Multi(int num1,int num2)
        //{
        //    return num1 * num2;
        //}
        //static int Biggest(int a,int b,int c)
        //{
        //    if(a>b && a>c){
        //        return a;
        //    }
        //    else if(b>a && b>c)
        //    {
        //        return b;
        //    }
        //    else
        //    {
        //        return c;
        //    }
        //}
        //static void Main(string[] args)
        //{
        //    Console.WriteLine(Add(3,4));
        //    Console.WriteLine(Multi(3,4));
        //    Console.WriteLine(Biggest(3,4,5));
        //}

        //Task1:
        //Console.WriteLine(Reverse(456));
        //static int Reverse(int n)
        //{
        //    int store = 0;
        //    int rev = 0;
        //    while (n > 0)
        //    {
        //        store = n % 10;
        //        n = n / 10;
        //        rev = rev * 10 + store;
        //    }
        //    return rev;
        //}
        //static void Main(string[] args)
        //{
        //    Console.WriteLine($"Reverse:{Reverse(456)}");
        //}

        //Console.WriteLine(factorial(12));
        //static int Fact(int n)

        //{
        //    int result = 1;
        //    for (int i = 1; i <= n; i++)
        //    {
        //             result*=i;
        //    }
        //    return result;
        //}
        //static void Main(string[] args)
        //{
        //    Console.WriteLine(Fact(5));
        //}

        //Console.WriteLine(FirstName("Kiran Kumar"));
        //Console.WriteLine(LastName("Kiran Kumar"));
        //static string First(string name)
        //{
        //    string store = name.Substring(0, 5);
        //    return store;
        //}
        //static string Last(string name)
        //{
        //    string store = name.Substring(6, 5);
        //    return store;
        //}
        //static void Main(string[] args)
        //{
        //    Console.WriteLine($"First Name:{First("Kiran Kumar")}");
        //    Console.WriteLine($"Last Name:{Last("Kiran Kumar")}");
        //}

        //IsLeapYear()

    }
}
