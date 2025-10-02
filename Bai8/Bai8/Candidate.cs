using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Candidate
    {
        protected string StaffCode;
        protected string HoTen;
        protected DateTime NgSinh;
        protected string DiaChi;
        protected string QueQuan;
        protected string SDT;
        protected string Email;

        public string staffCode { get => StaffCode; set => StaffCode = value; }
        public string hoTen { get => HoTen; set => HoTen = value; }
        public DateTime ngSinh { get => NgSinh; set => NgSinh = value; }
        public string diaChi { get => DiaChi; set => DiaChi = value; }
        public string queQuan { get => QueQuan; set => QueQuan = value; }
        public string sDT { get => SDT; set => SDT = value; }
        public string email { get => Email; set => Email = value; }


        public Candidate() { }

        public Candidate (string staffCode, string hoTen, DateTime ngSinh, string diaChi, string queQuan, string sDT, string email)
        {
            StaffCode = staffCode;
            HoTen = hoTen;
            NgSinh = ngSinh;
            DiaChi = diaChi;
            QueQuan = queQuan;
            SDT = sDT;
            Email = email;
        }
        public virtual void Nhap() { 
            Console.Write("Nhap ma nhan vien: ");
            StaffCode = Console.ReadLine();
            Console.Write("Nhap ho ten: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhap ngay sinh (dd/MM/yyyy): ");
            NgSinh = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
            Console.Write("Nhap dia chi: ");
            DiaChi = Console.ReadLine();
            Console.Write("Nhap que quan: ");
            QueQuan = Console.ReadLine();
            Console.Write("Nhap so dien thoai: ");
            SDT = Console.ReadLine();
            Console.Write("Nhap email: ");
            Email = Console.ReadLine();
        }

        public virtual void Xuat() { 
            Console.WriteLine($"Ma nhan vien: {StaffCode}");
            Console.WriteLine($"Ho ten: {HoTen}");
            Console.WriteLine($"Ngay sinh: {NgSinh:dd/MM/yyyy}");
            Console.WriteLine($"Dia chi: {DiaChi}");
            Console.WriteLine($"Que quan: {QueQuan}");
            Console.WriteLine($"So dien thoai: {SDT}");
            Console.WriteLine($"Email: {Email}");
        }

    }
}
