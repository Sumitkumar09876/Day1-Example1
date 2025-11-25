using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class MyEvent_EvtArgsExample
    {
        public EventHandler<EventArgs> eve_1;
        public void show_data()
        {
            Console.WriteLine("Enter UName as string");
            string uname2 = Console.ReadLine();
            Console.WriteLine("Entert PWD as String");
            string pwd2 = Console.ReadLine();
            if ((uname2 == "Admin") && (pwd2 == "Admin123"))
            {
                eve_1(this, new My_CustomEventArgsCls(uname2, pwd2));
            }
        }
    }
}
