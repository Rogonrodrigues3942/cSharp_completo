using System;
using System.Globalization;

namespace DateTimeClass90
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nClass #90 - DateTime\n\n");

            DateTime d1 = DateTime.Now;
            Console.WriteLine($"Actual Moment : {d1}");

            Console.WriteLine($"\nTicks: {d1.Ticks} nanoseconds.");

            //builders
            DateTime d2 = new DateTime(2025, 11, 25 );
            DateTime d3 = new DateTime(2026, 12, 15, 9, 20, 15);
            DateTime d4 = new DateTime(2026, 12, 15, 9, 20, 30, 500);

            DateTime d5 =  DateTime.Today;
            DateTime d6 = DateTime.UtcNow;

            //Parse applyinng
            DateTime d7 = DateTime.Parse("2000-10-15");
            DateTime d8 = DateTime.Parse("2000-10-15 20:45:15");
            DateTime d9 = DateTime.Parse("16-12-2026");
            DateTime d10 = DateTime.Parse("16-12-2026 20:46:58");


            //Parse Exact applyinng (format mask)
            DateTime d11 = DateTime.ParseExact("2026-12-17", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DateTime d12 = DateTime.ParseExact("17/12/2026 09:11:58", "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            //outputs
            Console.WriteLine($"\nd2:  {d2}");
            Console.WriteLine($"\nd3:  {d3}");
            Console.WriteLine($"\nd4:  {d4}");
            Console.WriteLine($"\nd5:  {d5}");
            Console.WriteLine($"\nd1:  {d1}");
            Console.WriteLine($"\nd6:  {d6}");
            Console.WriteLine($"\nd7:  {d7}");
            Console.WriteLine($"\nd8:  {d8}");
            Console.WriteLine($"\nd9:  {d9}");
            Console.WriteLine($"\nd10: {d10}");
            Console.WriteLine($"\nd11: {d11}");
            Console.WriteLine($"\nd12: {d12}");
        }
    }
}
