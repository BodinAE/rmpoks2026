using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rmpoks2026
{
    internal static class Lab1
    {
        static double a {  get; set; }
        static double b { get; set; }
        static double c { get; set; }
        static double sum { get; set; }
        static double result { get; set; }


        public static void Input(string prompt = "abc input")
        {
            Console.WriteLine(prompt);
            a = Inputs.Double("a: ");
            b = Inputs.Double("b: ");
            c = Inputs.Double("c: ");
        }

        public static void Output()
        {
            Console.WriteLine($"a = {a}\nc = {b}\na = {c}\nsum = {sum}\nresult = {result}");
        }

        public static void Sum()
        {
            sum = a + b + c;
        }

        public static void Multiply()
        {
            double mult = Inputs.Double("mult: ");
            result = sum * mult;
        }
    }
}
