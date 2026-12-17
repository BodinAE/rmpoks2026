using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026
{
    internal static class Lab4
    {
        private static int[] NArray(string name)
        {
            int[] arr = new int[Inputs.Int($"{name} arr length: ")];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = Inputs.Int($"{name} arr[{i}]: ");
            }
            return arr;
        }
        public static void PositiveSum()
        {
            int[] arr = NArray("PositiveSum");            
            int sum = 0;
            foreach (int i in arr)
            {
                if (i > 0) sum += i;
            }
            Console.WriteLine(sum);
        }
        public static void Average()
        {
            int[] arr = NArray("Average");
            double sum = arr.Sum();
            Console.WriteLine(sum/arr.Length);
        }
        public static void ZeroCount()
        {
            int[] arr = NArray("ZeroCount");
            int zerocount = 0;
            foreach (int i in arr)
            {
                if (i == 0) zerocount++;                
            }
            Console.WriteLine(zerocount);
        }
        public static void Index()
        {
            int[] arr = NArray("Index");
            List<int> index = new List<int>();
            int query = Inputs.Int("Find int: ");
            for (int i = 0;i < arr.Length;i++)
            {
                if (arr[i] == query) index.Add(i);
            }
            if (index.Count == 0) Console.WriteLine($"{query} not found");
            else
            {
                foreach (int i in index) Console.Write($"{i} ");
                Console.Write("\n");
            }
        }
        public static void RangeCount()
        {
            int[] arr = NArray("RangeCount");
            int low = Inputs.Int("Find int higher than: ");
            int high = Inputs.Int("Find int lower than: ");
            int count = 0;
            foreach(int i in arr) if (i >= low && i <= high) count++;
            Console.WriteLine(count);
        }
    }
}
