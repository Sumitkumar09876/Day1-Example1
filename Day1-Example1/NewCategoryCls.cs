using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class NewCategoryCls
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public NewCategoryCls()
        {
            Console.WriteLine("Default Constructor");
        }
        public NewCategoryCls(int CategoryId,string CategoryName)
        {
            this.CategoryId = CategoryId;
            this.CategoryName = CategoryName;
        }
        public void ShowCategories()
        {
            Console.WriteLine($"{this.CategoryId}, {this.CategoryName}");
        }
        
    }
}
