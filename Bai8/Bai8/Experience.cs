using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Experience : Candidate
    {
        private int ExpInYear;
        private string [] KyNang;
        private string NoiLamViec;
        public Experience() { }

        public Experience(string staffCode, string hoTen, DateTime ngSinh, string diaChi, string queQuan, string sDT, string email, int expInYear, string[] kyNang, string noiLamViec) : base(staffCode, hoTen, ngSinh, diaChi, queQuan, sDT, email)
        {
            ExpInYear = expInYear;
            KyNang = kyNang;
            NoiLamViec = noiLamViec;
        }

        public int expInYear { get => ExpInYear; set => ExpInYear = value; }
        public string[] kyNang { get => KyNang; set => KyNang = value; }
        public string noiLamViec { get => NoiLamViec; set => NoiLamViec = value; }


        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap so nam kinh nghiem: ");
            ExpInYear = int.Parse(Console.ReadLine());
            Console.Write("Nhap noi lam viec: ");
            NoiLamViec = Console.ReadLine();
            Console.Write("Nhap so ky nang: ");
            int n = int.Parse(Console.ReadLine());
            KyNang = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Ky nang {i + 1}: ");
                KyNang[i] = Console.ReadLine();
            }
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"So nam kinh nghiem: {ExpInYear}");
            Console.WriteLine($"Noi lam viec: {NoiLamViec}");
            Console.Write("Ky nang: ");
            foreach (var kn in KyNang)
            {
                Console.Write(kn + " ");
            }
            Console.WriteLine();
        }
    }
}
