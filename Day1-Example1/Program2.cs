using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    internal class Program2
    {
        enum Result { 
            Pass,Fail
        }
        static void Main(string[] args)
        {

            //Result res = Result.Pass;
            //switch (res)
            //{
            //    case Result.Pass:
            //        Console.WriteLine("Congratulations");
            //        break;
            //    case Result.Fail:
            //        Console.WriteLine("Fail");
            //        break;
            //}
            
            //DateTime with switch
            DayOfWeek day = DateTime.Now.DayOfWeek;
            switch (day)
            {
                case DayOfWeek.Sunday:
                case DayOfWeek.Saturday:
                    Console.WriteLine("Today is  Saturday");
                    break;
                default:
                    Console.WriteLine("Weekday");
                    break;
            }


        }
        
    }
    
}
