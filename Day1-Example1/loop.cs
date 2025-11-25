using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    internal class loop
    {
        static void Main(string[] args)
        {
            //int i = 1;
            //while (i <= 10)
            //{
            //    Console.WriteLine(i);
            //    i++;
            //}

            //int i = 1;
            //while (i <= 9)
            //{
            //    Console.WriteLine(i);
            //    i=i+2;
            //}

            //int i = 5;
            //while (i > 0)
            //{
            //    Console.WriteLine(i);
            //    i--;
            //}

            //int i = 2;
            //while (i <= 10)
            //{
            //    Console.WriteLine(i);
            //    i = i + 2;
            //}

            //int i = 1;
            //while (i <= 5)
            //{
            //    Console.WriteLine(i*i);
            //    i++;
            //}

            //Fibonacci series
            //int a = 0;
            //int b = 1;
            //int c;
            //int i;

            //Console.WriteLine($"{a} {b} ");
            //i = 2;
            //while (i < 10)
            //{
            //    c = a + b;
            //    Console.WriteLine($" {c}");
            //    a = b;
            //    b = c;
            //    i++;
            //}

            //For Loop
            //for(int i = 1; i < 10; i = i + 2)
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 5; i > 0; i--)
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 2; i <= 10; i = i + 2)
            //{
            //    Console.WriteLine(i);
            //}

            //for(int i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine(i*i);
            //}

            //Generate Multiplication table
            //int n = 7;
            //for(int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine($"{n} X {i} = {n*i}");
            //}

            //Display sum of 1 to 10 numbers
            //int sum = 0;
            //for(int i = 1; i <= 10; i++)
            //{
            //    sum = sum + i;
            //}
            //Console.WriteLine(sum);

            //Display factors of given number
            //Console.WriteLine("Enter the Number");
            //int num=int.Parse(Console.ReadLine());
            //Console.WriteLine($"Factors of {num}--");
            //for(int i = 1; i <= num; i++)
            //{
            //    if (num % i == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //Display count of Factors
            //Console.WriteLine("Enter the Number");
            //int num = int.Parse(Console.ReadLine());
            //int count = 0;
            //Console.WriteLine($"Factors of {num}--");
            //for (int i = 1; i <= num; i++)
            //{
            //    if (num % i == 0)
            //    {
            //        Console.WriteLine(i);
            //        count++;
            //    }
            //}
            //Console.WriteLine($"Counts of factors:{count}");

            //Display counts of even factors
            //Console.WriteLine("Enter the Number");
            //int num = int.Parse(Console.ReadLine());
            //int count = 0;
            //Console.WriteLine($"Factors of {num}--");
            //for (int i = 1; i <= num; i++)
            //{
            //    if (num % i == 0)
            //    {
            //        Console.WriteLine(i);
            //        if (i % 2 == 0)
            //        {
            //            count++;
            //        }
            //    }
            //}
            //Console.WriteLine($"Counts of factors:{count}");

            //Display counts of odd numbers
            //Console.WriteLine("Enter the Number");
            //int num = int.Parse(Console.ReadLine());
            //int count = 0;
            //Console.WriteLine($"Factors of {num}--");
            //for (int i = 1; i <= num; i++)
            //{
            //    if (num % i == 0)
            //    {
            //        Console.WriteLine(i);
            //        if (i % 2 != 0)
            //        {
            //            count++;
            //        }
            //    }
            //}
            //Console.WriteLine($"Counts of factors:{count}");

            //check the given number is prime or not
            //Console.WriteLine("Enter the number:");
            //int num = int.Parse(Console.ReadLine());
            //if(num<=1 || num==2 || num == 3)
            //{
            //    Console.WriteLine("Prime");
            //}
            //else if(num%2==0 || num % 3 == 0)
            //{
            //    Console.WriteLine("Not Prime");
            //}
            //else
            //{
            //    for (int i = 5; i * i < num; i += 6)
            //    {
            //        if (num % i == 0 || num % (i + 2) == 0)
            //        {
            //            Console.WriteLine("Not Prime");
            //            break;
            //        }
            //    }
            //    Console.WriteLine("Prime");
            //}

            //Do while loop
            //difference btw while and do while loop condition
            //int i=100;
            //while (i <= 10)
            //{
            //    Console.WriteLine(i);
            //    i++;
            //}
            //do
            //{
            //    Console.WriteLine(i);
            //    i++;
            //} while (i <= 10);

            //Menu Driven Program
            //Console.WriteLine("Enter the number:");
            //int n = int.Parse(Console.ReadLine());
            //int ch;
            //do
            //{
            //    Console.WriteLine("Menu\n 1.Next\n 2.Prev\n 3 Square\n 4.Cube\n 5.Exit");
            //    ch = int.Parse(Console.ReadLine());
            //    switch (ch)
            //    {
            //        case 1:
            //            Console.WriteLine(n + 1);
            //            break;
            //        case 2:
            //            Console.WriteLine(n - 1);
            //            break;
            //        case 3:
            //            Console.WriteLine(n * 1);
            //            break;
            //        case 4:
            //            Console.WriteLine(n * n * n);
            //            break;
            //        default:
            //            Console.WriteLine("Invaid");
            //            break;
            //    }
            //} while (n != 5);

            //Task1:Create a menu driven program for the following operations:
            //add,sub,multi,div,exit
            Console.WriteLine("Enter the no1:");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the no2:");
            int n2 = int.Parse(Console.ReadLine());
            int ch;
            do
            {
                Console.WriteLine("Menu\n 1.Add\n 2.Sub\n 3 Multi\n 4.div\n 5.Exit");
                ch = int.Parse(Console.ReadLine());
                switch (ch)
                {
                    case 1:
                        Console.WriteLine(n1+n2);
                        break;
                    case 2:
                        Console.WriteLine(n1 - n2);
                        break;
                    case 3:
                        Console.WriteLine(n1 * n2);
                        break;
                    case 4:
                        Console.WriteLine(n1/n2);
                        break;
                    default:
                        Console.WriteLine("Exit");
                        break;
                }
            } while (ch != 5);
        }
    }
}
