using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Banking_CustomException:ApplicationException
    {
        public Banking_CustomException()
        {

        }
        public Banking_CustomException(string message):base(message)
        {

        }
        public Banking_CustomException(string message,
           Exception innerexception) :
          base(message, innerexception)
        {

        }
    }
}
