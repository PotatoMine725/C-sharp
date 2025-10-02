using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class Candidate
    {
        private string hoTen;
        private DateTime ngSinh;
        private CN chuyenNganh;
        private String[] kyNang;

        public String Hoten
        {
            set
            { this.hoTen = value; }
            get
            { return this.hoTen; }
        }
        public DateTime NgaySinh
        {
            set
            { this.ngSinh = value; }
            get
            { return this.ngSinh; }
        }
        public CN ChuyenNganh
        {
            set
            { this.chuyenNganh = value; }
            get
            { return this.chuyenNganh; }
        }
        public String[] KyNang
        {
            set
            { this.kyNang = value; }
            get
            { return this.kyNang; }
        }
        public Candidate() { }
        public Candidate(string hoTen, DateTime ngSinh, CN chuyenNganh, String[] kyNang)
        {
            this.hoTen = hoTen;
            this.ngSinh = ngSinh;
            this.chuyenNganh = chuyenNganh;
            this.kyNang = kyNang;
        }
        public String this[int index]
        {
            set
            {
                if (index >= 0 && index < kyNang.Length)
                {
                    kyNang[index] = value;
                }
            }
            get
            {
                if (index >= 0 && index < kyNang.Length)
                {
                    return this.kyNang[index];
                }
                return null;
            }
        }
        public void Xuat()
        {
            Console.WriteLine("Ho ten: " + this.hoTen);
            Console.WriteLine("Ngay sinh: " + this.ngSinh.ToShortDateString());
            Console.WriteLine("Chuyen nganh: " + this.chuyenNganh);
            Console.WriteLine("Ky nang: " + string.Join(", ", this.kyNang));
        }
    }
}
