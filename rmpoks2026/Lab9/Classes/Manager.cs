using rmpoks2026.Lab9.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026.Lab9.Classes
{
    internal class Manager : IProductManager
    {
        public string Name { get; set; }

        public Manager(string name)
        {
            Name = name;
        }
    }
}
