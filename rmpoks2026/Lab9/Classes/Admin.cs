using rmpoks2026.Lab9.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026.Lab9.Classes
{
    internal class Admin : IProductManager, IUserManager
    {
        public string Name { get; set; }

        public Admin(string name)
        {
            Name = name;
        }
    }
}
