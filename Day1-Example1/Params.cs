using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    internal class Params
    {
        //static void DisplayArray(params int[] items)
        //{
        //    for(int i = 0; i < items.Length; i++)
        //    {
        //        Console.WriteLine(items[i]);
        //    }
        //}
        //static void Main()
        //{
        //    DisplayArray(10, 20, 30, 40, 50);
        //    DisplayArray(5, 15, 25);
        //    DisplayArray(100, 200, 300, 400, 500, 600, 700, 800, 900);
        //}

        //static int Sum(params int[] items)
        //{
        //    int sum = 0;
        //    for (int i = 0; i < items.Length; i++)
        //    {
        //        sum = sum + items[i];
        //        if (items[0] > items[1])
        //        {
        //            return items[0];
        //        }
        //        else
        //        {
        //            return items[1];
        //        }
        //    }
        //    return sum;
        //}
        //static int Biggest(params int[] items)
        //{
        //    for (int i = 0; i < items.Length; i++)
        //    {
        //        if (items[0] > items[1])
        //        {
        //            return items[0];
        //        }
        //        else
        //        {
        //            return items[1];
        //        }
        //    }
        //    return 0;

        //}
        //static void Main()
        //{
        //    Console.WriteLine($"Sum is:{Sum(10,20)}");
        //    Console.WriteLine($"Sum is:{Sum(10,20,45,64,4)}");
        //    Console.WriteLine($"Biggest is:{Biggest(10, 20)}");
        //}

        /*
         Task1: Fruits CRUD Operations using methods
        Fruits Menu
        1. Display All Fruits
        2. Add a fruit
        3. Search fruit index
        4. Edit Fruit
        5. Delete Fruit
        6. Exit
        Enter Choice:
         */
        //Not Working On hold
        //static void Display(params string[] fruit)
        //{
        //    for(int i = 0; i < fruit.Length; i++)
        //    {
        //        Console.WriteLine(fruit[i]);
        //    }
        //}
        //static void Add(params string[] fruit)
        //{
        //    for (int i = 0; i < fruit.Length; i++)
        //    {
        //        fruit[i] = Console.ReadLine();
        //    }
        //}
        //static void Search(params string[] fruit)
        //{
        //    Console.WriteLine("Enter fruit Name:");
        //    string name = Console.ReadLine();
        //    for (int i = 0; i < fruit.Length; i++)
        //    {
        //        if (name == fruit[i])
        //        {
        //            Console.WriteLine($"Index:{i}");
        //        }
        //    }
        //}
        //static void Edit(params string[] fruit)
        //{
        //    Console.WriteLine("Enter the index:");
        //    int index = int.Parse(Console.ReadLine());
        //    for (int i = 0; i < fruit.Length; i++)
        //    {
        //        if (i == index)
        //        {
        //            fruit[i] = Console.ReadLine();
        //        }
        //    }
        //}
        //static void Delete(params string[] fruit)
        //{
        //    Console.WriteLine("Enter the index:");
        //    int index = int.Parse(Console.ReadLine());
        //    for (int i = 0; i < fruit.Length; i++)
        //    {
        //        if (i == index)
        //        {
        //            fruit[i] = null;
        //        }
        //    }
        //}
        //static void Fruit(params string[] fruit)
        //{
        //    Console.WriteLine("Fruits Menu");
        //    Console.WriteLine("1. Display All Fruits");
        //    Console.WriteLine("2. Add a fruit");
        //    Console.WriteLine("3. Search fruit index");
        //    Console.WriteLine("4. Edit Fruit");
        //    Console.WriteLine("5. Delete Fruit");
        //    Console.WriteLine("6. Exit");
        //    Console.WriteLine("Enter the choice");
        //    Console.WriteLine();
        //    int ch = int.Parse(Console.ReadLine());
        //    do
        //    {
        //        switch (ch)
        //        {
        //            case 1:
        //                Display(fruit);
        //                break;
        //            case 2:
        //                Add(fruit);
        //                break;
        //            case 3:
        //                Search(fruit);
        //                break;
        //            case 4:
        //                Edit(fruit);
        //                break;
        //            case 5:
        //                Delete(fruit);
        //                break;
        //            case 6:
        //                Console.WriteLine("Exit");
        //                break;

        //        }
        //    } while (ch != 6);

        //}
        //static void Main()
        //{
        //    Fruit("Apple", "Mango", "Grapes", "Banana", "Orange");
        //}

        //* Task:
        //Read 3 digit integer and display in words
        //Read 4 digit integer and display in words
        //Read 5 digit integer and display in words
        static string[] ones = { "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        static string[] teens = { "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        static string[] tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

        static string NumberToWords(int num)
        {
            if (num == 0) return "zero";
            string words = "";
            if (num / 1000 > 0)
            {
                words += NumberToWords(num / 1000) + " thousand ";
                num %= 1000;
            }
            if (num / 100 > 0)
            {
                words += ones[num / 100] + " hundred ";
                num %= 100;
            }
            if (num > 0)
            {
                if (num < 10)
                {
                    words += ones[num];
                }
                else if (num < 20)
                {
                    words += teens[num - 10];
                }
                else
                {
                    words += tens[num / 10];
                    if (num % 10 > 0)
                    {
                        words += "-" + ones[num % 10];
                    }
                }
            }
            return words.Trim();
        }

        static void Main()
        {
            Console.Write("Enter a 3-digit number: ");
            int num3 = int.Parse(Console.ReadLine());
            Console.WriteLine($"In words: {NumberToWords(num3)}");

            Console.Write("Enter a 4-digit number: ");
            int num4 = int.Parse(Console.ReadLine());
            Console.WriteLine($"In words: {NumberToWords(num4)}");

            Console.Write("Enter a 5-digit number: ");
            int num5 = int.Parse(Console.ReadLine());
            Console.WriteLine($"In words: {NumberToWords(num5)}");
        }



    }
}
