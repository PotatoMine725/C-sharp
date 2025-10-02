namespace Bai7 { 
    
    class Program
    {
        static void Main(string[] args)
        {
            HinhTron ht = new HinhTron("Hinh tron 1", 5);
            ht.Xuat();
            Console.WriteLine("Chu vi: " + ht.TinhChuVi());
            Console.WriteLine("Dien tich: " + ht.TinhDienTich());
            ht.Kiemtra();
            HinhTron ht2 = new HinhTron("Hinh tron 2", -3);
            ht2.Xuat();
            Console.WriteLine("Chu vi: " + ht2.TinhChuVi());
            Console.WriteLine("Dien tich: " + ht2.TinhDienTich());
            ht2.Kiemtra();
            Console.ReadKey();
        }
    }
}