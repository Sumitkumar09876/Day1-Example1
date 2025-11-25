using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class My_CustomEventArgsCls : EventArgs
    {

        public string uname { get; set; }
        public string pwd { get; set; }
        public My_CustomEventArgsCls(string uname1, string pwd1)
        {
            this.uname = uname1;
            this.pwd = pwd1;
        }
    }
}
