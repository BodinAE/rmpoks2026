using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026
{
    internal static class Lab2
    {
        public static int Sum(int int1, int int2)
        {
            return int1 + int2;
        }

        public static int Sum(int int1, int int2, int int3)
        {
            return int1 + int2 + int3;
        }

        public static double Sum(int int1, int int2, double dub)
        {
            return (double)int1 + (double)int2 + dub;
        }

        public static double Sum(double dub1, double dub2)
        {
            return dub1 + dub2;
        }

        public static string Sum(string string1, string string2)
        {
            return $"{string1}{string2}";
        }
    }
}
