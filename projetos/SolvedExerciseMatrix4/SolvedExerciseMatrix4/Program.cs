namespace SolvedExerciseMatrix4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class # 81 - Matrix. \n\n");

            //Determining size of square matrix
            Console.Write("\nInserting integer to size of square matrix: ");
            int n = int.Parse(Console.ReadLine());

            //Creating matrix in stack
            int[,] matrix = new int[n, n];

            Console.WriteLine("\n");
            //Programming square matrix
            for (int i = 0; i < n; i++)
            {
                //Entering numbers in vector
                Console.Write($"Line #{i} - Entering {n} integers in vector: ");
                string[] values = Console.ReadLine().Split(' ');
                for (int j = 0; j < n; j++)
                {
                    matrix[i,j] = int.Parse(values[j]);
                }
            }

            //To show main diagonal
            Console.WriteLine("\nMain diagonal: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"{matrix[i,i]} ");
            }

            //counting negative numbers
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (matrix[i,j] < 0)
                    {
                        count++;
                    }
                }
            }

            //To show negative numbers
            Console.WriteLine($"\n\nNegative values: {count}.");


        }
    }
}
