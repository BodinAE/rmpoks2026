using rmpoks2026.Lab9.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026.Lab9.Classes
{
    internal class Shop
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Customer> Customers { get; set; } = new List<Customer>();

        public void AddProduct(IProductManager employee, Product product)
        {
            Products.Add(product);
        }

        public void EditProduct(IProductManager employee, string name, int price, int amount)
        {
            Product? product = Products.Find(prod => prod.Name == name);
            if (product != null)
            {
                if (price != -1) product.Price = price;
                if (amount != -1) product.Amount = amount;
            }
            else Console.WriteLine($"Product {name} not found");
        }

        public void AddCustomer(IUserManager employee, Customer customer)
        {
            Customers.Add(customer);
        }
    }
}
