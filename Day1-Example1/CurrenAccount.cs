using C_Sharp_Practice_Questions;
using Day1_Example1;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P7_FY_2025_ALL_CSHARP_EXAMPLES
{
    public class CurrentAccount : BankAccount, ITransaction, IROI
    {
        public int FromAccount { get; set; }
        public int ToAccount { get; set; }
        private const double MaxTransactionAmount = 200000; // Example higher limit

        public Enum_AccountType Enum_AccountType { get; private set; } = Enum_AccountType.Current;

        public CurrentAccount(int accNo, string name, double balance)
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
                    throw new Banking_CustomException("Insufficient funds.");
                Balance -= amount;
                Console.WriteLine($"Withdrawal successful. New Balance: {Balance}");
                Console.WriteLine("Result is {0}", Balance);
            }
            catch (Banking_CustomException ex1)
            {
                // File Name : 11-11-2025_AppError.txt
                string str1 = DateTime.Now.Day.ToString() +
                    "-" + DateTime.Now.Month.ToString() +
                    "-" + DateTime.Now.Year.ToString();
                string str2 = "_AppError.txt";
                string str3 = str1 + str2;
                string strpath = @"C:\P7-Foundation\Test\" + str3;
                using (FileStream fs = new FileStream(strpath,
                    FileMode.OpenOrCreate, FileAccess.ReadWrite))
                {
                    StreamWriter sw = new StreamWriter(fs);
                    sw.WriteLine("Hello World");
                    sw.WriteLine(ex1.Message);
                    sw.WriteLine(ex1.StackTrace.ToString());
                    sw.Flush();
                    sw.Close();
                }
            }
        }

        public void Deposit()
        {
            Console.Write("Enter amount to deposit: ");
            double amount = Convert.ToDouble(Console.ReadLine());
            if (amount > MaxTransactionAmount)
                throw new Banking_CustomException("Transaction exceeds max deposit limit!");
            Balance += amount;
            Console.WriteLine($"Deposit successful. New Balance: {Balance}");
        }

        public void FundTransfer()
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

        public override void CheckBalance()
        {
            Console.WriteLine($"Account Balance: {Balance}");
        }

        public void GetRateOfInterset()
        {
            Console.WriteLine("Current Account Interest Rate: 2% p.a.");
        }
    }
}