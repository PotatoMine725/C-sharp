using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Intern : Candidate
    {
        private int NamDuKienTN;
        private string ChuyenNganh;
        private string HocKy;
        private string Truong;
        public Intern() :base (){ }

        public Intern (string staffCode, string hoTen, DateTime ngSinh, string diaChi, string queQuan, string sDT, string email, int namDuKienTN, string chuyenNganh, string hocKy, string truong) : base(staffCode, hoTen, ngSinh, diaChi, queQuan, sDT, email)
        {
            NamDuKienTN = namDuKienTN;
            ChuyenNganh = chuyenNganh;
            HocKy = hocKy;
            Truong = truong;
        }
        public int namDuKienTN { get => NamDuKienTN; set => NamDuKienTN = value; }
        public string chuyenNganh { get => ChuyenNganh; set => ChuyenNganh = value; }
        public string hocKy { get => HocKy; set => HocKy = value; }
        public string truong { get => Truong; set => Truong = value; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap nam du kien tot nghiep: ");
            NamDuKienTN = int.Parse(Console.ReadLine());
            Console.Write("Nhap chuyen nganh: ");
            ChuyenNganh = Console.ReadLine();
            Console.Write("Nhap hoc ky dang hoc: ");
            HocKy = Console.ReadLine();
            Console.Write("Nhap truong: ");
            Truong = Console.ReadLine();
        }

        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"Nam du kien tot nghiep: {NamDuKienTN}");
            Console.WriteLine($"Chuyen nganh: {ChuyenNganh}");
            Console.WriteLine($"Hoc ky dang hoc: {HocKy}");
            Console.WriteLine($"Truong: {Truong}");
        }
    }
}
