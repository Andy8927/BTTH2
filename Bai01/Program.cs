namespace Bai01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] Calander = new int[5, 7];


            //int.TryParse()
            int month;
            int year;

            string M;
            string Y;
            do
            {
                Console.WriteLine("Please enter your month and year:");
                M = Console.ReadLine();
                Y = Console.ReadLine();
            } while (!int.TryParse(M, out month) || !int.TryParse(Y, out year));

            int date = 1;
            for (int i = 0; date <= SoNgay(month, year); i++)
            {
                for(int j = NgayTrongTuan(date, month, year); j < 7; j++)
                {
                    if (date > SoNgay(month, year))
                    {
                        break;
                    }
                    Calander[i, j] = date;
                    date++;
                    
                }

                if (date > SoNgay(month, year))
                {
                    break;
                }
                if (i == 4)
                {
                    i = -1;
                }
            }
            Console.WriteLine("Month: " + month.ToString("D2") + "/" + year);
            Console.WriteLine("Sun\tMon\tTue\tWed\tThu\tFri\tSat\t");
            Output(Calander);
            
        }

        static void Output(int[,] myMar)
        {
            for (int i = 0; i < myMar.GetLength(0); i++)
            {
                for (int j = 0; j < myMar.GetLength(1); j++)
                {
                    if (myMar[i, j] == 0) { Console.Write(" \t"); continue; }
                    Console.Write(myMar[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        //ham kiem tra nam nhuan
        static bool KTNhuan(int yy)
        {
            if ((yy % 4 == 0 && yy % 100 != 0) || yy % 400 == 0)
                return true;
            return false;
        }

        //ham tra ve so ngay hop le dua vao thang va nam
        static int SoNgay(int mm, int yy)
        {
            if (mm == 2)
                return (KTNhuan(yy) == true ? 29 : 28);
            else
                if (mm == 4 || mm == 6 || mm == 9 || mm == 11)
                return 30;
            return 31;
        }

        //kiem tra ngay hop le
        static bool KTNgay(int dd, int mm, int yy)
        {
            if (yy <= 0 || mm > 12 || mm <= 0)
                return false;
            else
                if (dd > SoNgay(mm, yy))
                return false;
            return true;
        }

        //Xuat ra ngay trong tuan cua ngay ay
        static int NgayTrongTuan(int Day, int Month, int Year)
        {
            int b = (14 - Month) / 12;
            int y = Year - b;
            int m = Month + 12 * b - 2;
            int ans = (Day + y + y / 4 - y / 100 + y / 400 + (31 * m) / 12) % 7;
            return ans;
        }
    }
}