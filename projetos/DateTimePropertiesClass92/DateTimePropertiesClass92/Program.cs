using System;
namespace DateTimePropertiesClass92
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class #92 - DateTime properties\n\n");

            //Object DateTime
            DateTime d = new DateTime(2001, 8, 15, 13, 45, 58, 275);
            Console.WriteLine(d);

            //DateTime outputs 
            Console.WriteLine("\n\nOutputs DateTime object:\n");
            Console.WriteLine($"1)  Date: {d.Date}");
            Console.WriteLine($"2)  Day: {d.Day}");
            Console.WriteLine($"3)  Day of week: {d.DayOfWeek}");
            Console.WriteLine($"4)  Day of Year: {d.DayOfYear}");
            Console.WriteLine($"5)  Hour: {d.Hour}");
            Console.WriteLine($"6)  Kind: {d.Kind}");
            Console.WriteLine($"7)  Milisecond: {d.Millisecond}");
            Console.WriteLine($"8)  Minute: {d.Minute}");
            Console.WriteLine($"9)  Month: {d.Month}");
            Console.WriteLine($"10) Second: {d.Second}");
            Console.WriteLine($"11) Ticks: {d.Ticks} nanoseconds");
            Console.WriteLine($"12) TimeOfDay: {d.TimeOfDay}");
            Console.WriteLine($"13) Year: {d.Year}");

            //Formatting
            DateTime d1 = new DateTime(2001, 8, 15, 13, 45, 58);
            string s1 = d1.ToLongDateString();
            string s2 = d1.ToShortDateString();
            string s3 = d1.ToLongTimeString();
            string s4 = d1.ToShortTimeString();
            string s5 = d1.ToString();
            string s6 = d1.ToString("yyyy.MM.dd hh:mm:ss");
            string s7 = d1.ToString("yyyy.MM.dd hh:mm:ss.ffff");

            //Formatting outputs 
            Console.WriteLine($"\n\nNormal: {d1}");
            Console.WriteLine($"ToLongDateString: {s1}");
            Console.WriteLine($"ToShortDateString: {s2}");
            Console.WriteLine($"ToLongTimeString: {s3}");
            Console.WriteLine($"ToShortTimeString: {s4}");
            Console.WriteLine($"ToString: {s5}");
            Console.WriteLine($"Formating Mask: {s6}");
            Console.WriteLine($"Formating Mask 2: {s7}");




        }
    }
}
