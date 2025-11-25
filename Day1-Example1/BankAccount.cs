using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7_FY_2025_ALL_CSHARP_EXAMPLES
{
    public abstract class BankAccount
    {
        public int AccountNo { get; set; }
        public string AccountHolderName { get; set; }
        public double Balance { get; set; }




        public void OpenAccount()
        {

        }
        public void EditAccount()
        {

        }
        public void CloseAccount()
        {

        }
        public abstract void CheckBalance();

    }
}