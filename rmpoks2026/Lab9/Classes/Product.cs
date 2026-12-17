using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace rmpoks2026.Lab9.Classes
{
    internal class Product : IStoreItem
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int Amount { get; set; }

        public Product(string name, int price, int amount)
        {
            if (price < 0) price = 0;
            if (amount < 0) amount = 0;
            Name = name;
            Price = price;
            Amount = amount;
        }

        public void ChangeName(string name)
        {
            Name = name;
        }

        public void ChangePrice(int price)
        {
            if (price < 0) price = 0;
            Price = price;
        }

        public void ChangeAmount(int amount)
        {
            if (amount < 0) amount = 0;
            Amount = amount;
        }
    }
}
