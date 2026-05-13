using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
    public class Product
    {
        public int id;
        public string ? name;
        public double price;
        public int stock;
       // public double value;

        public Product()
        {

        }
        public Product(int id, string name, double price, int stock)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.stock = stock;
           // this.value = price * stock;
        }
    }
}
