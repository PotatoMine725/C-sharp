using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Hinh
    {
        private string tenHinh;
        public string TenHinh
        {
            get { return tenHinh; }
            set { tenHinh = value; }
        }
        public Hinh() { }

        public Hinh(string tenHinh)
        {
            this.tenHinh = tenHinh;
        }
        public virtual void Xuat()
        {
            Console.WriteLine("Hinh: " + tenHinh);
        }
        public virtual double DienTich()
        {
            return 0;
        }
        public virtual double ChuVi()
        {
            return 0;
        }
    }
}
