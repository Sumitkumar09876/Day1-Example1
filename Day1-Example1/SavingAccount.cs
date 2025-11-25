using Day1_Example1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7_FY_2025_ALL_CSHARP_EXAMPLES
{
    public class SavingAccount : BankAccount, ITransaction, IROI
    {
        public int FromAccount { get; set; }
        public int ToAccount { get; set; }
        private const double MaxTransactionAmount = 100000; // Example value

        public Enum_AccountType Enum_AccountType { get; private set; } = Enum_AccountType.Saving;

        public SavingAccount(int accNo, string name, double balance)
        {
            AccountNo = accNo;
            AccountHolderName = name;
            Balance = balance;
        }

        public void WithDraw()
        {
            try
            {
                Console.Write("Enter amount to withdraw: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                if (amount > MaxTransactionAmount)
                    throw new Banking_CustomException("Transaction exceeds max withdrawal limit!");
                if (amount > Balance)
                    throw new Exception("Insufficient funds.");
                Balance -= amount;
                Console.WriteLine($"Withdrawal successful. New Balance: {Balance}");
            }
            catch (Banking_CustomException b1)
            {
                Console.WriteLine("Error is {0]", b1.Message);
                Console.WriteLine("Complete Error details {0}", b1.StackTrace);
            }
        }

        public void Deposit()
        {
            try
            {
                Console.Write("Enter amount to deposit: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                if (amount > MaxTransactionAmount)
                    throw new Banking_CustomException("Transaction exceeds max deposit limit!"); 
                Balance += amount;
                Console.WriteLine($"Deposit successful. New Balance: {Balance}");
            }
            catch (Banking_CustomException b1)
            {
                Console.WriteLine("Complete error is {0}", b1.StackTrace);
            }
        }

        public void FundTransfer()
        {
            try
            {
                Console.Write("Enter destination account number: ");
                ToAccount = Convert.ToInt32(Console.ReadLine());
                Console.Write("Enter amount to transfer: ");
                double amount = Convert.ToDouble(Console.ReadLine());
                if (amount > MaxTransactionAmount)
                    throw new Banking_CustomException("Transaction exceeds max fund transfer limit!");
                if (amount > Balance)
                    throw new Exception("Insufficient funds for transfer.");
                Balance -= amount;
                Console.WriteLine($"Transferred {amount} to Account {ToAccount}. Remaining Balance: {Balance}");
            }
            catch(Banking_CustomException b1)
            {
                Console.WriteLine("Complete error is {0}",b1.StackTrace);
            }
            }

        public override void CheckBalance()
        {
            Console.WriteLine($"Account Balance: {Balance}");
        }

        public void GetRateOfInterset()
        {
            Console.WriteLine("Saving Account Interest Rate: 4% p.a.");
        }
    }
}