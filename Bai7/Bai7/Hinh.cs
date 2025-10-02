using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    abstract class Hinh
    {
        private string tenHinh;
        public string TenHinh
        {
            get { return tenHinh; }
            set { tenHinh = value; }
        }
        public abstract double TinhChuVi();
        public abstract double TinhDienTich();

        public Hinh(string tenHinh)
        {
            this.tenHinh = tenHinh;
        }
        public virtual void Xuat() { 
            Console.WriteLine("Ten hinh: " + tenHinh);
        }

        public abstract void Kiemtra();
    }
}
