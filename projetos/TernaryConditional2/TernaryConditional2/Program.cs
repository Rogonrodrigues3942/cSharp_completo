using System;
using System.Globalization;

namespace TernaryConditional2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Reinforce ternary conditional expression.\n\n");

            Console.Write("Type purchase value to get a discount: $ ");
            double value = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double discount = (value >= 100) ? value * 0.1 : value * 0.05;

            Console.WriteLine($"Discount = $ {discount.ToString("F2", CultureInfo.InvariantCulture)}");

        }
    }
}
