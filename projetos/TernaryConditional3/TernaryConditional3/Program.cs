using System;
using System.Globalization;

namespace TernaryConditional3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n Reinfornce knowledge - Ternary Conditional #3.\n\n");

            Console.Write("Type purchase value to get a discount: $ ");
            double purchase = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            //Ternary conditionalexperssion
            double discount = (purchase >= 200) ? purchase * 0.1: purchase * 0.05;
            Console.WriteLine($"Discount = $ {discount.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
