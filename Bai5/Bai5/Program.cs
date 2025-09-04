namespace Bai5
{
    enum CN { IS, SE, NW, SC, AI }

    internal class Program
    {
        static void Main(string[] args)
        {
            Candidate c = new Candidate();
            c.Hoten = "Nguyen Van A";
            c.NgaySinh = new DateTime(2000, 1, 1);
            c.ChuyenNganh = CN.IS;
            c.KyNang = new String[] { "Java", "C#", "Python" };
            //c[0] = "Java";
            //Console.WriteLine("Ho ten: " + c.Hoten);
            //Console.WriteLine("Ngay sinh: " + c.NgaySinh.ToShortDateString());
            //Console.WriteLine("Chuyen nganh: " + c.ChuyenNganh);
            //Console.WriteLine("Ky nang: " + string.Join(", ", c.KyNang));
            c.Xuat();
        }
    }
}