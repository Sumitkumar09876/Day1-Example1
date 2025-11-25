using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class Ex_ArrayList
    {
        public void ShowData_ArrayList()
        {
            ArrayList alist = new ArrayList();
            alist.Add("pppp");
            alist.Add(934);
            alist.Add('S');
            alist.Add(3434.45d);
            alist.Add(true);
            //foreach (var i in alist)
            //{
            //    Console.WriteLine("Result is {0}", i.ToString());
            //}
            IEnumerator ir = alist.GetEnumerator();
            while (ir.MoveNext())
            {
                Console.WriteLine(ir.Current);
            }

            alist.RemoveAt(3);

            IEnumerator ir1 = alist.GetEnumerator();
            while (ir1.MoveNext())
            {
                Console.WriteLine(ir1.Current);
            }
                       //Index,value
            alist.Insert(3, 544.56d);
                      
            IEnumerator ir2 = alist.GetEnumerator();
            while (ir2.MoveNext())
            {
                Console.WriteLine(ir2.Current);
            }

            int y1=alist.Count;
            Console.WriteLine($"Length of the arraylist:{y1}");

            int y2 = alist.Capacity;
            Console.WriteLine($"Capacity of the arraylist:{y2}");

        }

        public void Ex_SortedList()
        {
            SortedList list = new SortedList();
            //list[0] = "PPPP";
            //list[1] = 454;
            //list[2] = 'S';
            //list[3] = 454.45d;
            //list[4] = true;

            list.Add(1,"pppp");
            list.Add(2,934);
            list.Add(3,'S');
            list.Add(4,3434.45d);
            list.Add(5,true);

            foreach (var i in list.Values)
            {
                Console.WriteLine(i.ToString());
            }

        }
        public void Ex_HashTable()
        {
            Hashtable ht = new Hashtable();
            ht.Add("1", "PPPPP");
            ht.Add("2", 'P');
            ht.Add("3", 34343);
            ht.Add("4", true);

            foreach (var r1 in ht.Values)
            {
                Console.WriteLine("Result of Hastable is {0}",
                    r1.ToString());
            }
        }

        public void Ex_StringCollections()
        {
            StringCollection sd1 = new StringCollection();
            sd1.Add("PPP1");
            sd1.Add("David1");
            sd1.Add("James1");
            foreach (var i1 in sd1)
                Console.WriteLine(i1);
        }

        public void Ex_Stack()
        {
            Stack s1 = new Stack();
            s1.Push(90);
            s1.Push("PPPP");
            s1.Push(900.00);
            foreach (var s2 in s1)
                Console.WriteLine(s2);
            s1.Pop();
        }
        public void Ex_Queue()
        {
            Queue q1 = new Queue();
            q1.Enqueue(90);
            q1.Enqueue(9000.00);
            q1.Enqueue("PPPP");
            q1.Enqueue("XXX");
            foreach (var r1 in q1)
                Console.WriteLine(r1);
            q1.Dequeue();


        }
        public static void Main(string[] args)
        {
            Ex_ArrayList ea = new Ex_ArrayList();
            //ea.ShowData_ArrayList();
            Console.WriteLine("\nSorted List");
            ea.Ex_SortedList();
            Console.WriteLine("\nHashTable");
            ea.Ex_HashTable();
            Console.WriteLine("\nStringCollection");
            ea.Ex_StringCollections();
            Console.WriteLine("\nStack");
            ea.Ex_Stack();
            Console.WriteLine("\nQueue");
            ea.Ex_Queue();
        }
    }
}
