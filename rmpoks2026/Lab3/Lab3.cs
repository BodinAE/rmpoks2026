using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026
{
    internal static class Lab3
    {
        public static void For()
        {
            int num = Inputs.Int("for num: ");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{num} X {i} \t= {num*i}");
            }
        }

        public static void While()
        {
            int num = Inputs.Int("while num: ");
            while (num > 0)
            {
                Console.Write($"{num}, ");
                num--; 
            }
            Console.WriteLine("Start!");
        }

        public static void DoWhile()
        {
            string reply;
            do
            {
                reply = Inputs.String("Continue? Input yes or no. ").ToLower();
            } while ((reply != "yes") && (reply != "no"));
        }

        public static void ForEach()
        {
            int count = 0;
            int length = Inputs.Int("foreach arrlength: ");
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = Inputs.Int($"foreach arr[{i}]: ");
            }
            foreach (int i in arr)
            {
                if (i > 10) count++;
            }
            Console.WriteLine($"nums higher than 10: {count}");
        }
    }
}
