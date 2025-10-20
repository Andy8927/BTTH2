namespace Bai05
{
    // Lop co so
    class KhuDat
    {
        public string DiaDiem { get; set; }
        public double GiaBan { get; set; }
        public double DienTich { get; set; }

        public virtual void Nhap()
        {
            Console.Write("Nhap dia diem: ");
            DiaDiem = Console.ReadLine();

            Console.Write("Nhap gia ban (VND): ");
            GiaBan = double.Parse(Console.ReadLine());

            Console.Write("Nhap dien tich (m2): ");
            DienTich = double.Parse(Console.ReadLine());
        }

        public virtual void Xuat()
        {
            Console.WriteLine($"Dia diem: {DiaDiem}, Gia ban: {GiaBan:N0} VND, Dien tich: {DienTich} m2");
        }
    }

    // Lop NhaPho ke thua KhuDat
    class NhaPho : KhuDat
    {
        public int NamXayDung { get; set; }
        public int SoTang { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap nam xay dung: ");
            NamXayDung = int.Parse(Console.ReadLine());

            Console.Write("Nhap so tang: ");
            SoTang = int.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Nha Pho] Dia diem: {DiaDiem}, Gia ban: {GiaBan:N0} VND, Dien tich: {DienTich} m2, Nam XD: {NamXayDung}, So tang: {SoTang}");
        }
    }

    // Lop ChungCu ke thua KhuDat
    class ChungCu : KhuDat
    {
        public int Tang { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap tang: ");
            Tang = int.Parse(Console.ReadLine());
        }

        public override void Xuat()
        {
            Console.WriteLine($"[Chung Cu] Dia diem: {DiaDiem}, Gia ban: {GiaBan:N0} VND, Dien tich: {DienTich} m2, Tang: {Tang}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<KhuDat> danhSach = new List<KhuDat>();

            Console.Write("Nhap so luong bat dong san: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhap loai (1.Khu dat, 2.Nha pho, 3.Chung cu): ");
                int loai = int.Parse(Console.ReadLine());

                KhuDat item;
                if (loai == 1) item = new KhuDat();
                else if (loai == 2) item = new NhaPho();
                else item = new ChungCu();

                Console.WriteLine($"--- Nhap thong tin {i + 1} ---");
                item.Nhap();
                danhSach.Add(item);
            }

            Console.WriteLine("\n=== DANH SACH BAT DONG SAN ===");
            foreach (var item in danhSach)
                item.Xuat();

            // Tong gia ban
            double tongGia = danhSach.Sum(x => x.GiaBan);
            Console.WriteLine($"\nTong gia ban tat ca: {tongGia:N0} VND");

            // Loc dieu kien
            Console.WriteLine("\n=== Cac khu dat >100m2 hoac nha pho >60m2 va nam xay dung >=2019 ===");
            foreach (var item in danhSach)
            {
                if ((item is KhuDat && !(item is NhaPho) && !(item is ChungCu) && item.DienTich > 100) ||
                    (item is NhaPho np && np.DienTich > 60 && np.NamXayDung >= 2019))
                {
                    item.Xuat();
                }
            }

            // Tim kiem
            Console.WriteLine("\n=== TIM KIEM ===");
            Console.Write("Nhap dia diem can tim (co the nhap mot phan): ");
            string key = Console.ReadLine().ToLower();

            Console.Write("Nhap gia toi da: ");
            double giaTK = double.Parse(Console.ReadLine());

            Console.Write("Nhap dien tich toi thieu: ");
            double dtTK = double.Parse(Console.ReadLine());

            Console.WriteLine("\nKet qua tim kiem:");
            var ketQua = danhSach.Where(x =>
                (x is NhaPho || x is ChungCu) &&
                x.DiaDiem.ToLower().Contains(key) &&
                x.GiaBan <= giaTK &&
                x.DienTich >= dtTK);

            if (ketQua.Count() == 0)
            {
                Console.WriteLine("Khong co khu dat nao hop voi thong tin cua nguoi dung.");
                return;
            }

            foreach (var item in ketQua)
                item.Xuat();

            Console.WriteLine("\n=== Ket thuc chuong trinh ===");
        }
    }
}
