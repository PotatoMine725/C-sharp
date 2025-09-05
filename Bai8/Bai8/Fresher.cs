using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Fresher : Candidate
    {
        private int NamTotNghiep;
        private string XepLoai;
        private string TruongTotNghiep;
        public Fresher() { }

        public Fresher(string staffCode, string hoTen, DateTime ngSinh, string diaChi, string queQuan, string sDT, string email, int namTotNghiep, string xepLoai, string truongTotNghiep) : base(staffCode, hoTen, ngSinh, diaChi, queQuan, sDT, email)
        {
            NamTotNghiep = namTotNghiep;
            XepLoai = xepLoai;
            TruongTotNghiep = truongTotNghiep;
        }

        public int namTotNghiep { get => NamTotNghiep; set => NamTotNghiep = value; }
        public string xepLoai { get => XepLoai; set => XepLoai = value; }
        public string truongTotNghiep { get => TruongTotNghiep; set => TruongTotNghiep = value; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhap nam tot nghiep: ");
            NamTotNghiep = int.Parse(Console.ReadLine());
            Console.Write("Nhap xep loai: ");
            XepLoai = Console.ReadLine();
            Console.Write("Nhap truong tot nghiep: ");
            TruongTotNghiep = Console.ReadLine();
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"Nam tot nghiep: {NamTotNghiep}");
            Console.WriteLine($"Xep loai: {XepLoai}");
            Console.WriteLine($"Truong tot nghiep: {TruongTotNghiep}");
        }
    }
}
