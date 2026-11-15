namespace SolvedExerciseMatrix3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class # 81 - Matrix. \n\n");
            Console.Write("Inserting size of square matrix: ");
            int n = int.Parse(Console.ReadLine());

            //To create matrix in stack
            int[,] matr = new int[n, n];

            for (int i = 0; i < n; i++)
            {

                Console.Write($"\nAdding 3 numbers in line # {i}: ");
                string[] values = Console.ReadLine().Split(" ");

                for (int j = 0; j < n; j++)
                {

                    matr[i, j] = int.Parse(values[j]);
                }

            }

            Console.WriteLine("\nRender main diagonal: ");
            for (int i = 0; i < n; i++) Console.Write($"{matr[i, i]} ");

            int count = 0;

            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) if (matr[i, j] < 0) count++;
            Console.WriteLine($"\n\nNegative numbers: {count}");
            
            Console.WriteLine("\n\nThe end of exercise");
        }
    }
}
