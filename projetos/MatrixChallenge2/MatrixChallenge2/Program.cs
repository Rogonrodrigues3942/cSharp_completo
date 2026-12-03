using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MatrixChallenge2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class 82 - Matrix challenge\n\n");

            //Fazer um programa para ler dois números inteiros M e N
            Console.Write("Type integer to size lines: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Type integer to size columns: ");
            int n = int.Parse(Console.ReadLine());

            //Depois ler uma matriz de M linhas por N colunas;
            int[,] matr = new int[m, n];


            //Inserir números inteiros, podendo haver repetições;
            Console.WriteLine($"\nMatrix {m}x{n}");

            for (int i = 0; i < m; i++)
            {
                Console.Write($"Type {n} integers, separating by space: ");
                string[] values = Console.ReadLine().Split(" ");
                for (int j = 0; j < n; j++)
                {
                    matr[i, j] = int.Parse(values[j]);
                }
            }

            Console.WriteLine("\n");
            //foreach (int elem in matr)
            //{
            //    Console.WriteLine(elem);
            //}

            //Em seguida, ler um número inteiro X que pertence à matriz.
            //Console.Write($"Type an integer to search: ");
            //int number = int.Parse(Console.ReadLine());
            //Para cada ocorrência de X, mostrar os valores à: esquerda, acima, à direita e abaixo de X
            //Locate(matr, number);
            Locate(matr);



        }

        //static void Locate(int[,] matr, int number)
        static void Locate(int[,] matr)
        {
            Console.WriteLine($"\nFunction Locate --> runing.\n");
            //Console.WriteLine($"\nFunction Locate --> selected number: {number}.\n");

            foreach (int elem in matr)
            {
                Console.WriteLine(elem);
            }

            Console.WriteLine($"Matrix size: {matr.Length}.\n ");
            Console.WriteLine($"Matrix lines: {matr.GetLength(0)}.\n ");
            Console.WriteLine($"Matrix columns: {matr.GetLength(1)}.\n ");

            //Em seguida, ler um número inteiro X que pertence à matriz.
            Console.Write($"Type an integer to search: ");
            int number = int.Parse(Console.ReadLine());

            for (int i = 0; i < matr.GetLength(0); i++)
            {
                for (int j = 0; j < matr.GetLength(1); j++)
                {
                    if (matr[i, j] == number)
                    {

                        Console.WriteLine($"Number {number} is located.");
                        ShowNumbers(matr, i, j);
                    }
                }
            }

            //Para cada ocorrência de X, mostrar os valores à: esquerda, acima, à direita e abaixo de X

        }

        static void ShowNumbers(int[,] matr, int i, int j)
        {
            //Para cada ocorrência de X, mostrar os valores à: esquerda, acima, à direita e abaixo de X
            int left = j - 1;
            int right = j + 1;
            int up = i - 1;
            int down = i + 1;

            try
            {
                Console.WriteLine("\n");

                if ((i > -1 && i < matr.GetLength(0)) && (left > -1 && left < matr.GetLength(1)))
                {
                    int leftNumber = matr[i, left];
                    Console.WriteLine($"Left number: {leftNumber}");
                }
                else
                {
                    Console.WriteLine("Left: there is no number this position.");
                }

                if ((up > -1 && up < matr.GetLength(0)) && (j > -1 && j < matr.GetLength(1)))
                {
                    int upNumber = matr[up, j];
                    Console.WriteLine($"Up number: {upNumber}");
                }
                else
                {
                    Console.WriteLine("Up: there is no number this position.");
                }

                if ((i > -1 && i < matr.GetLength(0)) && (right > -1 && right < matr.GetLength(1)))
                {
                    int rightNumber = matr[i, right];
                    Console.WriteLine($"Right number: {rightNumber}");
                }
                else
                {
                    Console.WriteLine("Right: there is no number this position.");

                }

                if ((down > -1 && down < matr.GetLength(0) ) && (j > -1 && j < matr.GetLength(1)))
                {

                    int downNumber = matr[down, j];
                    Console.WriteLine($"Down number: {downNumber}");
                }
                else
                {
                    Console.WriteLine("Down: there is no number this position.");

                }


            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }


        }

    }
}
