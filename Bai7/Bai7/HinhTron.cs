using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    class HinhTron : Hinh, IHinh
    {
        private double r;
        public double R
        {
            get { return r; }
            set { r = value; }
        }
        public HinhTron(string tenHinh, double r) : base(tenHinh)
        {
            this.r = r;
        }
        public override void Xuat() { 
            base.Xuat();
            Console.WriteLine("Ban kinh: " + r);
        }
        public override double TinhChuVi()
        {
            return 2 * Math.PI * r;
        }
         public override double TinhDienTich()
        {
            return Math.PI * r * r;
        }
        public override void Kiemtra()
        {
            if (r <= 0)
            {
                Console.WriteLine("Ban kinh khong hop le!");
            }
            else
            {
                Console.WriteLine("Ban kinh hop le!");
            }
        }
    }
}
