using System;
namespace FunctionToString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nClass #89 - Interesting functions to string.\n\n");

            string original = "abcde FGHIJ ABC abc DEFG    ";

            //Interestin functions
            string s1 = original.ToUpper();
            string s2 = original.ToLower();
            string s3 = original.Trim();
            string s3_1 = original.Trim().ToUpper();
            string s3_2 = original.Trim().ToLower();

            //Location per position in string. 
            int pos1 = original.IndexOf("bc");
            int pos2 = original.LastIndexOf("bc");

            //cut in string range.
            string s4 = original.Substring(3);
            string s5 = original.Substring(3, 5);

            //replace characters
            string s6 = original.Replace('a', 'x');
            string s7 = original.Replace("abc", "xy");

            //Is null or white space
            bool b1 = String.IsNullOrEmpty(original);
            bool b2 = String.IsNullOrWhiteSpace(original);

            //Output functions
            Console.WriteLine($"Original: **{original}**");
            Console.WriteLine($"ToUpper: **{s1}**");
            Console.WriteLine($"ToLower: **{s2}**");
            Console.WriteLine($"Trim: **{s3}**");
            Console.WriteLine($"Trim & ToUpper: **{s3_1}**");
            Console.WriteLine($"Trim & ToLower: **{s3_2}**");
            Console.WriteLine($"IndexOf : {pos1}");
            Console.WriteLine($"LastIndexOf: {pos2}");
            Console.WriteLine($"Substring(3): {s4}");
            Console.WriteLine($"substring(3, 5): {s5}");
            Console.WriteLine($"Replace('a','x'): **{s6}**");
            Console.WriteLine($"Replace(\"abc\", \"xy\"): **{s7}**");
            Console.WriteLine($"IsNullOrEmpty: {b1}");
            Console.WriteLine($"IsNullOrWhiteSpace: {b2}");
        }
    }
}
