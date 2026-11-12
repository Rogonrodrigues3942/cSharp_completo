namespace SolvedExerciseMatrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class 81 - Solved Exercise Matriz\n\n");

            Console.Write("Inserting integer for size of matrix:  ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"Size of matrix: {n} x {n}.");

            int [,] matr = new int[n,n];
            for (int i = 0; i < n;  i++)
            {
                string[] values = Console.ReadLine().Split(' ');
                for (int j = 0; j < n; j++)
                {

                    matr[i,j] = int.Parse(values[j]);  
                }
            }

            Console.WriteLine("\n\nDiagonal Principal");

           for (int i = 0;i < n; i++)
            {
                Console.Write($" {matr[i,i]} ");
            }

            Console.WriteLine("\n");

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0;j < n; j++)
                {
                    if (matr[i,j] < 0) count ++;
                }
            }

            Console.WriteLine($"Negative numbers: {count}.");

        }
    }
}
