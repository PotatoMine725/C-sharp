
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class TamGiac : Hinh
    {
        private double a, b, c;
        public double A
        {
            get { return a; }
            set { a = value; }
        }
        public double B
        {
            get { return b; }
            set { b = value; }
        }
        public double C
        {
            get { return c; }
            set { c = value; }
        }
        public TamGiac() { }
        public TamGiac(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
        public void Xuat()
        {
            Console.WriteLine("Tam giac co 3 canh: " + a + ", " + b + ", " + c);
            Console.WriteLine("Dien tich: " + DienTich());
            Console.WriteLine("Chu vi: " + ChuVi());
        }
        public double DienTich()
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
        public double ChuVi()
        {
            return a + b + c;
        }
    }
}
