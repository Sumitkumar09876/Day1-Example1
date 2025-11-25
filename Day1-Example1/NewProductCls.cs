using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1_Example1
{
    public class NewProductCls : NewCategoryCls
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Price { get; set; }

        public NewProductCls(int categoryid,
            string categoryname,
            int productid, string productname, int price) :
            base(categoryid, categoryname)
        {
            this.ProductId = productid;
            this.ProductName = productname;
            this.Price = price;
            Console.WriteLine("Sub Class constructor is invoked {0},{1},{2},{3},{4}", categoryid,
                CategoryName, productid, productname, price);
        }
        public void ShowProducts()
        {
            base.ShowCategories();
            Console.WriteLine("Enter Category ID as integer");
            this.CategoryId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Category Name as string");
            this.CategoryName = Console.ReadLine();
            Console.WriteLine("Enter Product Id as integer");
            this.ProductId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Product Name as string");
            this.ProductName = Console.ReadLine();
            Console.WriteLine("Enter Price as integer");
            this.Price = Convert.ToInt32(Console.ReadLine());
        }
        public void DispData()
        {
            Console.WriteLine("Result of both category and product is {0},{1},{2},{3},{4}",
               this.CategoryId, this.CategoryName,this.ProductId, this.ProductName, this.Price);

        }
        static void Main(string[] args)
        {

            NewProductCls p1 = new NewProductCls(1, "Electronics", 101, "Smart Watch", 9000);
            p1.ShowProducts();
            p1.DispData();
            p1.ShowCategories();


        }
    }
}