namespace MatrixChallenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Class 82 - Matrix challenge\n\n");

            //Fazer um programa para ler dois números inteiros M e N
            Console.Write("Type integer to size of lines: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Type integer to size of columns: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"\nMatrix {m}x{n}");

            //Depois ler uma matriz de M linhas por N colunas;
            int[,] matr = new int[m, n];
            //Inserir números inteiros, podendo haver repetições;
            for (int i = 0; i < m; i++)
            {
                Console.WriteLine($"Type {n} integers to separate by space: ");
                string[] vector = Console.ReadLine().Split(" ");

                for (int j = 0; j < n; j++)
                {
                    matr[i, j] = int.Parse(vector[j]);
                }
            }

            foreach (int i in matr)
            {
                Console.WriteLine(i);
            }

            //Em seguida, ler um número inteiro X que pertence à matriz.
            Console.Write("\n\nType integer to be founding: ");
            int number = int.Parse(Console.ReadLine());

            Console.WriteLine("\n\nTo find by number");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    //Console.WriteLine($" number: {matr[i,j]};");
                    if (number == matr[i, j])
                    {
                        Console.WriteLine($" Number found. Position: matr[{i},{j}]");
                        Locate(m, n, i, j, matr);

                    }
                }
            }

            //Para cada ocorrência de X, mostrar os valores à
            //esquerda, acima, à direita e abaixo de X
        }

        static int Locate(int line, int col, int i, int j, int[,] matr)
        {
            int lineBefore = i - 1;
            int lineAfter = i + 1;
            int columnBefore = j - 1;
            int columnAfter = j + 1;

            Console.WriteLine("\nFunction Locate\n");
            Console.WriteLine($"Position: {i},{j}.");
            try
            {

                if (lineBefore > -1 && lineBefore < line ) Console.WriteLine(matr[lineBefore, j]);

                if (columnBefore > -1 && columnBefore < col) Console.WriteLine(matr[i, columnBefore]);

                if (lineAfter > -1 && lineAfter < line) Console.WriteLine(matr[lineAfter, j]);

                if (columnAfter > -1 && columnAfter < col) Console.WriteLine(matr[i, columnAfter]);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }


            return 0;
        }
    }


}


