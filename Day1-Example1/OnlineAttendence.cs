using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class EnterName
    {
        public event EventHandler<BannedUserEventArgs> ev_banUser;
        public void User()
        {
            Console.WriteLine("Enter the name:");
            string name = Console.ReadLine();
            if((name=="Jack" || name=="Steven" || name=="Mathew") && (ev_banUser != null))
            {
                ev_banUser(this, new BannedUserEventArgs(name));
            }
            else 
            {
                Console.WriteLine("Welcome to "+name);
            }
        }
    }
    public class OnlineAttendence
    {
        public static void Main(string[] args)
        {
            EnterName ename = new EnterName();
            ename.ev_banUser += WarningAlarm;
            ename.User();
            Console.Read();
      }
        static void WarningAlarm(object sender, BannedUserEventArgs e)
        {
            Console.WriteLine("{0} Users Found. Sending Email to Administration.", e.Name);
            Console.WriteLine("Email Sent.");
            Console.WriteLine("Warning Alarm Started.");
            Console.WriteLine("Press Ctrl + c to stop the alarm");
            for (; ; )
            {
                Console.Beep();
                System.Threading.Thread.Sleep(100);
            }
        }
    }
}
