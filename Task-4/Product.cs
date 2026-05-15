using System;

namespace Task_4
{
    public class Product
    {
        private int id;
        private string name;
        private double price;
        private int stock;

        public Product()
        {

        }
        public Product(int id, string name, double price, int stock)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.stock = stock;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name 
        {
            get { return name; }
            set { name = value; }
        }

        public double Price 
        {
            get { return price; }
            set { price = value; }
        }

        public int Stock 
        {
            get { return stock; }
            set { stock = value; }
        }

    }
}
