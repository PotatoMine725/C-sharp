using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Tron : Hinh
    {
        private double r;
        public double R
        {
            get { return r; }
            set { r = value; }
        }
        public Tron() : base() { }

        public Tron(string tenHinh, double r) : base(tenHinh)
        {
            this.r = r;
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine("Ban kinh: " + r);
            Console.WriteLine("Dien tich: " + (Math.PI * r * r));
            Console.WriteLine("Chu vi: " + (2 * Math.PI * r));
        }
        public override double DienTich()
        {
            return Math.PI * r * r;
        }
        public override double ChuVi()
        {
            return 2 * Math.PI * r;
        }
    }
}
