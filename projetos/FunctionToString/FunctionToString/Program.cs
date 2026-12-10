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


            //Output functions
            Console.WriteLine($"Original: **{original}**");
            Console.WriteLine($"ToUpper: **{s1}**");
            Console.WriteLine($"ToLower: **{s2}**");
            Console.WriteLine($"Trim: **{s3}**");
            Console.WriteLine($"Trim & ToUpper: **{s3_1}**");
            Console.WriteLine($"Trim & ToLower: **{s3_2}**");
            Console.WriteLine($" : ** **");
        }
    }
}
