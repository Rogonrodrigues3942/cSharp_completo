using System;
using System.Globalization;
namespace TimeSpan91
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class # 91 - TimeSpan\n\n");

            Console.WriteLine("Constructors\n");
            TimeSpan t1 = new TimeSpan();
            TimeSpan t2 = new TimeSpan(900000000L);
            TimeSpan t3 = new TimeSpan(2, 11, 21); //^params hh, mm, ss
            TimeSpan t4 = new TimeSpan(1, 2, 11, 21); //^params dd, hh, mm, ss
            TimeSpan t5 = new TimeSpan(1, 2, 11, 21, 321); //^params dd, hh, mm, ss, ms

            //outputs Constructors
            Console.WriteLine($"t1: {t1}");
            Console.WriteLine($"t2: {t2}");
            Console.WriteLine($"t3: {t3}");
            Console.WriteLine($"t4: {t4}");
            Console.WriteLine($"t5: {t5}");

            Console.WriteLine("\n\nTicks -> nanosegundos - outputs\n");
            Console.WriteLine($"t3.Ticks: {t3.Ticks} nanosegundos.");
            Console.WriteLine($"t4.Ticks: {t4.Ticks} nanosegundos.");
            Console.WriteLine($"t5.Ticks: {t5.Ticks} nanosegundos.");

            Console.WriteLine("\n\nFrom methods\n");
            TimeSpan t6 = TimeSpan.FromDays(1.5);
            TimeSpan t7 = TimeSpan.FromHours(23);
            TimeSpan t8 = TimeSpan.FromMinutes(3);
            TimeSpan t9 = TimeSpan.FromSeconds(3);
            TimeSpan t10 = TimeSpan.FromMilliseconds(3);
            TimeSpan t11 = TimeSpan.FromMicroseconds(3);
            TimeSpan t12 = TimeSpan.FromTicks(450000000L);


            //From methods outuputs
            Console.WriteLine($"t6  - FromDays:         {t6}");
            Console.WriteLine($"t7  - FromHours:        {t7}");
            Console.WriteLine($"t8  - FromMinutes:      {t8}");
            Console.WriteLine($"t9  - FromSeconds:      {t9}");
            Console.WriteLine($"t10 - FromMiliseconds:  {t10}");
            Console.WriteLine($"t11 - FromMircoseconds: {t11}");
            Console.WriteLine($"t12 - FromTicks:        {t12}");




        }
    }


}
