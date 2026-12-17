using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026.Lab7
{
    internal class CashPayment : IPayment
    {
        public void Pay(int amount)
        {
            Console.WriteLine($"Paid {amount} with cash");
        }
    }
}
