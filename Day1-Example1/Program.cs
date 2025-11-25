using C_Sharp_Practice_Questions;
using P7_FY_2025_ALL_CSHARP_EXAMPLES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Remoting.Services;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Program
    {
        static Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();
        static int nextAccountNo = 1001;
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        static void Main(string[] args)
        {

            //Create Object
            //Demo demoObj = new Demo();

            //Call Method
            //demoObj.Print();

            //Static Method
            //ClassName.MethodName();
            //Demo.GetCount();

            //Customer customerObj = new Customer();
            //Console.WriteLine("Enter ID:");
            //customerObj.CustomerId = int.Parse(Console.ReadLine());

            //Console.WriteLine("Enter name:");
            //customerObj.CustomerName = Console.ReadLine();

            //Console.WriteLine("Enter Number:");
            //customerObj.ContactNumber = long.Parse(Console.ReadLine());

            // customerObj.RegisterCustomer(customerObj.CustomerId,
            //    customerObj.CustomerName, customerObj.ContactNumber);

            //customerObj.PrintCustomer();

            //Console.WriteLine("Enter Location:");
            //customerObj.workLocation = Console.ReadLine();
            //bool availability = customerObj.CheckProjectAvailability(customerObj.workLocation);
            //Console.WriteLine(availability);
            //Console.WriteLine("Enter the Number:");
            //int num = int.Parse(Console.ReadLine());
            //if (num == 0)
            //{
            //    Console.WriteLine("Number is Zero");
            //}
            //else if (num % 2 == 0)
            //{
            //    Console.WriteLine($"{num} Number is even");
            //}
            //else
            //{
            //    Console.WriteLine($"{num} Number is odd");
            //}


            //Console.WriteLine("Enter the Number");
            //int num = int.Parse(Console.ReadLine());
            //if (num <= 100 & num >= 0)
            //{
            //    Console.WriteLine("Valid Number");
            //}
            //else
            //{
            //    Console.WriteLine("Not a Valid Number");
            //}
            //Console.WriteLine("Enter marks for m:");
            //int m = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter marks for p:");
            //int p = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter marks for c:");
            //int c = int.Parse(Console.ReadLine());
            //int total = m + p + c;
            //int avg = total / 3;
            //Console.WriteLine($"Result:{total} out of 300");
            //if (m >= 35 & p>=35 & c>=35)
            //{
            //    Console.WriteLine("Pass:ALl subject are greater than 35");
            //}
            //else
            //{
            //    Console.WriteLine("Fail");
            //}
            //if (avg >= 75)
            //{
            //    Console.WriteLine("Grade is A+");
            //}
            //else if (avg >= 60 & avg<=75)
            //{
            //    Console.WriteLine("Grade is A");
            //}
            //else if (avg >= 50 & avg<=60)
            //{
            //    Console.WriteLine("Grade is B");
            //}
            //else if (avg >= 35 & avg<=50)
            //{
            //    Console.WriteLine("Grade is C");
            //}
            //else
            //{
            //    Console.WriteLine("Fail");
            //}

            //Task 3
            //Console.WriteLine("Enter the character:");
            //char ch = char.Parse(Console.ReadLine());
            //if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
            //{
            //    Console.WriteLine("Character is a vowel");
            //}
            //else
            //{
            //    Console.WriteLine("Character is a Consonant");
            //}

            //Task 4
            //Console.WriteLine("Enter the letter");
            //char ch = char.Parse(Console.ReadLine());
            //if(ch >=65 & ch <= 90)
            //{
            //    Console.WriteLine("It is upper case letter");
            //}
            //else if (ch >=97 & ch <= 122)
            //{
            //    Console.WriteLine("It is a lower case letter");
            //}
            //else
            //{
            //    Console.WriteLine("Special character");
            //}
            //Console.WriteLine("Enter your choice[1-4]: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //switch (n)
            //{
            //    case 1:
            //        Console.WriteLine("Sunday doctor Dermotologis");
            //        break;
            //    case 2:
            //        Console.WriteLine("Monday doctor gynic");
            //        break;
            //    case 3:
            //        Console.WriteLine("Tuesday doctor general physician");
            //        break;
            //    case 4:
            //        Console.WriteLine("Wednesday doctor dentist");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid choice");
            //        break;
            //}

            //switch case
            //This is used to have constant expression as input and multiple cases to match the input
            //Task1:Read a no. and display it's related month name


            //Task 2
            //Console.WriteLine("Enter the choice [1-4]:");
            //int num = int.Parse(Console.ReadLine());
            //switch (num)
            //{
            //    case 1:
            //        Console.WriteLine("Next");
            //        break;
            //    case 2:
            //        Console.WriteLine("Previous:");
            //        break;
            //    case 3:
            //        Console.WriteLine("Square:");
            //        break;
            //    case 4:
            //        Console.WriteLine("Cube:");
            //        break;
            //    default:
            //        Console.WriteLine("Invlaid:");
            //        break;
            //}

            //Task 3:
            //Console.WriteLine("Enter the First number:");
            //int num1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter the second number:");
            //int num2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter the choice(1. Addition, 2. Subtraction, 3. Multiplication, 4. Division):");
            //int ch = int.Parse(Console.ReadLine());
            //switch (ch)
            //{
            //    case 1:
            //        Console.WriteLine($"Addition:{(num1 + num2)}");
            //        break;
            //    case 2:
            //        Console.WriteLine($"Subtraction:{(num1 - num2)}");
            //        break;
            //    case 3:
            //        Console.WriteLine($"Multiplication:{(num1 * num2)}");
            //        break;
            //    case 4:
            //        Console.WriteLine($"Division:{(num1 / num2)}");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid choice");
            //        break;
            //}

            //Constants
            //Enum
            //Ex_HomeLoan l2 = new Ex_HomeLoan();
            //Ex_LoanCls l1 = new Ex_LoanCls();
            //double result1 = l2.GetTotalAmount(9000);
            //double result2 = l2.GetTotalAmount(9000,200);
            //Console.WriteLine("Result of total amount with 1 argument is {0}", result1);
            //Console.WriteLine("Result of total amount with 2 argument is {0}", result2);

            // Create an object
            Employee emp = new Employee { Id = 1, Name = "Alice" };

            // Serialize to JSON
            string jsonString = JsonSerializer.Serialize(emp);
            Console.WriteLine("Serialized JSON: " + jsonString);

            // Deserialize back to object
            Employee deserializedEmp = JsonSerializer.Deserialize<Employee>(jsonString);
            Console.WriteLine("Deserialized Employee: Id={0}, Name={1}", deserializedEmp.Id, deserializedEmp.Name);
            while (true)
            {
                Console.WriteLine("\n--- Banking System Menu ---");
                Console.WriteLine("1. Create Saving Account");
                Console.WriteLine("2. Create Current Account");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Fund Transfer");
                Console.WriteLine("6. Check Balance");
                Console.WriteLine("7. Get Rate of Interest");
                Console.WriteLine("8. Exit");
                Console.Write("Choose option: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                try
                {
                    switch (choice)
                    {
                        case 1:
                            CreateAccount(Enum_AccountType.Saving);
                            break;
                        case 2:
                            CreateAccount(Enum_AccountType.Current);
                            break;
                        case 3:
                            DoTransaction("deposit");
                            break;
                        case 4:
                            DoTransaction("withdraw");
                            break;
                        case 5:
                            DoTransaction("fundtransfer");
                            break;
                        case 6:
                            CheckAccountBalance();
                            break;
                        case 7:
                            ShowRateOfInterest();
                            break;
                        case 8:
                            Console.WriteLine("Thank you!");
                            return;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Banking_CustomException ex)
                {
                    Console.WriteLine($"Transaction Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

           
            }
            

        }
        public static void Ex_JSON()
        {
            //MyNewCls c1 = new MyNewCls { empid = 1, empname = "James", empsalary = 89000 };
            List<MyNewCls> c1 = new List<MyNewCls>()
     {
         new MyNewCls{empid=1,empname="David",empsalary=9000},
         new MyNewCls{empid=2,empname="Eric",empsalary=10000},
         new MyNewCls{empid=3,empname="James",empsalary=11000},
         new MyNewCls{empid=4,empname="Chris",empsalary=12000},
         new MyNewCls{empid=5,empname="Jayson",empsalary=15000}
     };
            //Seralize (JSON)
            string json_ex = JsonSerializer.Serialize(c1);
            Console.WriteLine($"Json Seralization is Done....{json_ex}");
            //Deseralize (JSON to TXT)
            List<MyNewCls> e10 = JsonSerializer.Deserialize<List<MyNewCls>>(json_ex);
            Console.WriteLine("Deserialized Employee Details are:");
            foreach (var emp in e10)
            {
                Console.WriteLine($"{emp.empid}, {emp.empname}, {emp.empsalary}");
            }



        }

        static void CreateAccount(Enum_AccountType type)
        {
            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Initial Balance: ");
            double balance = Convert.ToDouble(Console.ReadLine());

            BankAccount account = null;
            if (type == Enum_AccountType.Saving)
                account = new SavingAccount(nextAccountNo, name, balance);
            else
                account = new CurrentAccount(nextAccountNo, name, balance);

            accounts.Add(nextAccountNo, account);
            Console.WriteLine($"{type} Account created with Number: {nextAccountNo}");
            nextAccountNo++;
        }

        static int PromptAccountNo()
        {
            Console.Write("Enter Account No: ");
            return Convert.ToInt32(Console.ReadLine());
        }

        static void DoTransaction(string operation)
        {
            int accNo = PromptAccountNo();
            if (!accounts.ContainsKey(accNo))
            {
                Console.WriteLine("Account not found.");
                return;
            }
            ITransaction account = accounts[accNo] as ITransaction;
            switch (operation.ToLower())
            {
                case "deposit":
                    account.Deposit();
                    break;
                case "withdraw":
                    account.WithDraw();
                    break;
                case "fundtransfer":
                    account.FundTransfer();
                    break;
            }
        }

        static void CheckAccountBalance()
        {
            int accNo = PromptAccountNo();
            if (!accounts.ContainsKey(accNo))
            {
                Console.WriteLine("Account not found.");
                return;
            }
            accounts[accNo].CheckBalance();
        }
        

        static void ShowRateOfInterest()
        {
            int accNo = PromptAccountNo();
            if (!accounts.ContainsKey(accNo))
            {
                Console.WriteLine("Account not found.");
                return;
            }
            IROI roiAcc = accounts[accNo] as IROI;
            roiAcc.GetRateOfInterset();
        }

    }
}
