using System.Runtime.InteropServices;

namespace SolvedExerciseMatrix2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class #81 - Solved Exercise Matrix - # 2");

            //Determinating square matrix dimension
            Console.Write("Digite um inteiro para derterminar o tamanho da matriz: ");
            int n = int.Parse(Console.ReadLine());

            //Create matrix
            int[,] matr = new int[n, n];

            //Create loop to inserting
            for(int i = 0; i < n; i++)
            {
                Console.Write($"\nInserting {n} values in line #{i}: ");
                string[] values = Console.ReadLine().Split(" ");
                for (int j = 0; j < n; j++)
                {
                    Console.WriteLine($"columns {j}");
                    matr[i,j] = int.Parse(values[j]); 
                }

            }

            Console.WriteLine("\nRender main diagonal");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"{ matr[i,i]} ");
            }

            //Negative numbers
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matr[i,j] < 0 ) count ++;
                }
            }
            Console.WriteLine($"\n\nNegative numbers: {count}");


            Console.WriteLine("\nTHE END.\n");
        }
    }
}
