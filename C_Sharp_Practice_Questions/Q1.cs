
//C#Practice Questions.pdf(Q1)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_Practice_Questions
{
    public class Q1
    {
        public int AcNumber { get; set; }
        public string AcHolderName { get; set; }
        public int AcBalance { get; set; }
        public string AcType { get; set; }
        public int AcMinBalance { get; set; }
        public bool CreateNewAccount(int AcNumber, String AcHolderName, String AcType, int Deposit)
        {
            this.AcBalance = Deposit;
            this.AcType = AcType;
            this.AcHolderName = AcHolderName;
            this.AcNumber = AcNumber;
            if (AcType == "Savings")
            {
                AcMinBalance = 1000;
            }
            if (AcType == "Current")
            {
                AcMinBalance = 25000;
            }
            if (Deposit < AcMinBalance)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
            public void ShowAcInfo()
            {
                
            }

    }
}
