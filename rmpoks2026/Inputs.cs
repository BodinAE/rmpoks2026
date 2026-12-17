using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026
{
    internal static class Inputs
    {
        public static int Int(string prompt)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out result))
                {
                    return result;
                }
                Console.WriteLine("Invalid input");
            }
        }

        public static double Double(string prompt)
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out result))
                {
                    return result;
                }
                Console.WriteLine("Invalid input");
            }
        }

        public static string String(string prompt)
        {
            string result;
            while (true)
            {
                Console.Write(prompt);
                if (!string.IsNullOrEmpty(result = Console.ReadLine()))
                {
                    return result;
                }
                Console.WriteLine("Invalid input");
            }
        }

    }
}
