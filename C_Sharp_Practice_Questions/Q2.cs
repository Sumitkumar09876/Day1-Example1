//First class and method ToString()
//Last updated: 8 / 23 / 2020 ⁃ Difficulty: Intermediate
//Create a C# program that requests three names of people from the user and stores them in an
//array of objects of type Person. To do this, first create a Person class that has a Name property
//of type string and override the ToString() method.

//End the program by reading people and executing the ToString() method on the screen.

//Input
//Juan
//Sara
//Carlos

//Output
//Hello! My name is Juan
//Hello! My name is Sara
//Hello! My name is Carlos

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_Practice_Questions
{
    public class Person
    {
        public string Name { get; set; }
        public override string ToString()
        {
            return $"Hello My name is {Name}";
        }
    }
    public class Q2
    {
    static void Main(string[] args)
        {
            Console.WriteLine("Enter the 3 Names:");
            string name1 = Console.ReadLine();
            string name2 = Console.ReadLine();
            string name3 = Console.ReadLine();

            Person[] people = new Person[3];
            people[0] = new Person { Name = name1 };
            people[1] = new Person { Name = name2 };
            people[2] = new Person { Name = name3 };

            foreach (Person person in people)
                Console.WriteLine(person);
        }
    }
}
