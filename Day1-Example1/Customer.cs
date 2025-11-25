using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    internal class Customer
    {
        public int CustomerId;
        public string CustomerName;
        public long ContactNumber;
        public string workLocation;
        public bool projectAvailability;

        public bool CheckProjectAvailability(string location)
        {
            if (location == "Bangalore")
            {
                projectAvailability = true;
            }
            else
            {

                projectAvailability = false;
            }
            return projectAvailability;
        }
        public void RegisterCustomer(int id,string name,long phoneNumber)
        {
            CustomerId=id;
            CustomerName=name;
            ContactNumber=phoneNumber;
        }
        public void PrintCustomer()
        {
            Console.WriteLine(CustomerId + " " + CustomerName + " " + ContactNumber);
            //Console.WriteLine("{0} {1} {2}",CustomerId,CustomerName,ContactNumber);
        }
    }
}
