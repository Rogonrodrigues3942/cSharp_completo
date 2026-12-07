using System;
using System.Globalization;

namespace TernaryConditional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class #88 Ternary Conditional.\n\n");

            Console.Write("Type price: $ ");
            double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double discount = (price  >= 100 ) ? price * 0.1 : price * 0.05;

            Console.WriteLine($"Discount: $ {discount:F3};");

            Console.WriteLine("\n\n");
        }
    }
}
