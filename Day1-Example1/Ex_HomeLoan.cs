using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Ex_HomeLoan : Ex_LoanCls
    {
        double amount1;
        public override double GetTotalAmount(double amount)
        {
            this.amount1 = amount + 350;
            return this.amount1;
        }
        public new double GetTotalAmount(double amount,double newinterest) {
            this.amount1 = amount + newinterest + 900;
            return this.amount1;
        }
    }
}
