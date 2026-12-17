using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026.Lab9.Classes
{
    internal class Customer
    {
        public string Name { get; set; }
        public int Balance { get; set; }
        public List<Product> Cart { get; set; }
        public Customer(string name, int balance)
        {
            Name = name;
            if (balance < 0) balance = 0;
            Balance = balance;
            Cart = new List<Product>();
        }

        public void AddToCart(Product product)
        {
            if (Cart.Count < 5)
            {
                if (product.Amount > 0)
                {
                    Cart.Add(product);
                }
                else Console.WriteLine($"No {product.Name} in stock");
            }
            else Console.WriteLine("Cart Full");
        }

        public int CartSum()
        {
            int sum = 0;
            foreach (Product product in Cart)
            {
                sum += product.Price;
            }
            return sum;
        }

        public void Checkout()
        {
            if (Balance > CartSum())
            {
                foreach (Product product in Cart)
                {
                    product.Amount--;
                }
                Balance -= CartSum();
                Cart.Clear();
            }
            else Console.WriteLine("Not enough balance");
        }
    }
}
