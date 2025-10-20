using System;
using System.Collections.Generic;

namespace Bai04
{
    class PhanSo : IComparable<PhanSo>
    {
        public int Tu { get; set; }      // Tu so
        public int Mau { get; set; }     // Mau so

        // Constructor
        public PhanSo(int tu = 0, int mau = 1)
        {
            if (mau == 0)
                throw new ArgumentException("Mau so khong duoc bang 0!");
            Tu = tu;
            Mau = mau;
            RutGon();
        }

        // Rut gon phan so
        public void RutGon()
        {
            int gcd = UCLN(Math.Abs(Tu), Math.Abs(Mau));
            Tu /= gcd;
            Mau /= gcd;
            if (Mau < 0)
            {
                Mau *= -1;
                Tu *= -1;
            }
        }

        // Tim uoc chung lon nhat
        private static int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int temp = a % b;
                a = b;
                b = temp;
            }
            return a;
        }

        // ToString de in ra de nhin
        public override string ToString()
        {
            if (Mau == 1) return Tu.ToString();
            return $"{Tu}/{Mau}";
        }

        // Toan tu cong
        public static PhanSo operator +(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau + b.Tu * a.Mau, a.Mau * b.Mau);
        }

        // Toan tu tru
        public static PhanSo operator -(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Mau - b.Tu * a.Mau, a.Mau * b.Mau);
        }

        // Toan tu nhan
        public static PhanSo operator *(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.Tu * b.Tu, a.Mau * b.Mau);
        }

        // Toan tu chia
        public static PhanSo operator /(PhanSo a, PhanSo b)
        {
            if (b.Tu == 0)
                throw new DivideByZeroException("Khong the chia cho 0");
            return new PhanSo(a.Tu * b.Mau, a.Mau * b.Tu);
        }

        // So sanh de sap xep
        public int CompareTo(PhanSo other)
        {
            double ps1 = (double)Tu / Mau;
            double ps2 = (double)other.Tu / other.Mau;
            return ps1.CompareTo(ps2);
        }

        // Ham nhap phan so
        public void Nhap()
        {
            Console.Write("Nhap tu so: ");
            Tu = int.Parse(Console.ReadLine());

            Console.Write("Nhap mau so: ");
            Mau = int.Parse(Console.ReadLine());

            RutGon();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap 2 phan so");
            PhanSo ps1 = new PhanSo();
            PhanSo ps2 = new PhanSo();
            ps1.Nhap();
            ps2.Nhap();

            Console.WriteLine($"\nPhan so 1: {ps1}");
            Console.WriteLine($"Phan so 2: {ps2}");

            Console.WriteLine("\nKet qua:");
            Console.WriteLine($"Tong: {ps1 + ps2}");
            Console.WriteLine($"Hieu: {ps1 - ps2}");
            Console.WriteLine($"Tich: {ps1 * ps2}");
            Console.WriteLine($"Thuong: {ps1 / ps2}");

            Console.WriteLine("\nNhap mang phan so");
            Console.Write("Nhap so luong phan so: ");
            int n = int.Parse(Console.ReadLine());

            List<PhanSo> list = new List<PhanSo>();
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Phan so thu {i + 1}:");
                PhanSo ps = new PhanSo();
                ps.Nhap();
                list.Add(ps);
            }

            Console.WriteLine("\nDanh sach phan so:");
            foreach (var ps in list)
                Console.Write(ps + "\t");

            // Tim phan so lon nhat
            PhanSo max = list[0];
            foreach (var ps in list)
                if (ps.CompareTo(max) > 0)
                    max = ps;

            Console.WriteLine($"\n\nPhan so lon nhat: {max}");

            // Sap xep tang dan
            list.Sort();
            Console.WriteLine("\nDanh sach sau khi sap xep tang dan:");
            foreach (var ps in list)
                Console.Write(ps + "\t");

            Console.WriteLine();
        }
    }
}
