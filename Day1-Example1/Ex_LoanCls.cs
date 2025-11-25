using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Ex_LoanCls
    {
        double TotalAmount;
        public virtual double GetTotalAmount(double amount)
        {
            return TotalAmount;
        }
        public double GetTotalAmount(double amount ,double interest)
        {
            return amount + interest;
        }
    }
}
