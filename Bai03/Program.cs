namespace Bai03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            int m;

            string row;
            string column;
            do
            {
                Console.WriteLine("Nhap so dong va cot cho ma tran:");
                row = Console.ReadLine();
                column = Console.ReadLine();
            } while (!int.TryParse(row, out n) || !int.TryParse(column, out m));

            int[,] Mar = new int[n, m];

            Console.WriteLine("Nhap cac phan tu cho ma tran:");
            Input(Mar);

            //Console.WriteLine("The matrix:");
            Output(Mar);
            Console.WriteLine();

            Console.WriteLine("Nhap so can tim:");
            int k = Convert.ToInt32(Console.ReadLine());
            FindNum(Mar, k);

            int p = 0;
            Console.WriteLine("Cac phan tu la so nguyen to trong ma tran:");
            PrintPrimes(Mar, ref p);
            if (p != 0)
            {
                Console.WriteLine("Dong co nhieu so nguyen to nhat la dong thu: " + RowWithMostPrime(Mar));
            }
        }

        static void Input(int[,] myMar)
        {
            Random random = new Random();
            for (int i = 0; i < myMar.GetLength(0); i++)
            {
                for (int j = 0; j < myMar.GetLength(1); j++)
                {
                    myMar[i, j] = random.Next(1, 101);
                }
            }
        }

        static void Output(int[,] myMar)
        {
            Random random = new Random();

            for (int i = 0; i < myMar.GetLength(0); i++)
            {
                for (int j = 0; j < myMar.GetLength(1); j++)
                {
                    Console.Write(myMar[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        static void FindNum(int[,] myMar, int k)
        {
            bool found = false;
            for (int i = 0; i < myMar.GetLength(0); i++)
            {
                for (int j = 0; j < myMar.GetLength(1); j++)
                {
                    if (myMar[i, j] == k)
                    {
                        Console.WriteLine($"Tim thay {k} o vi tri [{i},{j}]");
                        found = true;
                    }
                }
            }
            if (!found)
            {
                Console.WriteLine($"So {k} khong co trong ma tran.");
            }
        }

        static bool CheckPrime(int num)
        {
            bool chek = true;

            for (int i = 2; i * i <= num; i++)
            {
                if (num % i == 0)
                {
                    return chek = false;
                }
            }

            return chek;
        }

        static void PrintPrimes(int[,] myMar, ref int p)
        {
            bool hasPrime = false;
            for (int i = 0; i < myMar.GetLength(0); i++)
            {
                for (int j = 0; j < myMar.GetLength(1); j++)
                {
                    if (CheckPrime(myMar[i, j]) && myMar[i,j] != 1)
                    {
                        hasPrime = true;
                        p = 1;
                        Console.Write($"{myMar[i, j]}\t");
                    }
                }
            }
            if (!hasPrime)
            {
                p = 0;
                Console.WriteLine("Khong co so nguyen to trong ma tran");
            }
            Console.WriteLine();
        }

        static int RowWithMostPrime(int[,] a)
        {
            int PCount = 0;
            int row = 0;

            for (int i = 0; i < a.GetLength(0); i++)
            {
                int count = 0;
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    if (CheckPrime(a[i, j]))
                        count++;
                }
                if (count > PCount)
                {
                    PCount = count;
                    row = i;
                }
            }
            return row + 1;
        }
    }
}