namespace Bai6
{
    internal class Program()
    {
        static void Main(string[] args)
        {
            Hinh hinh = new Hinh();
            hinh.Xuat();

            TamGiac tg1 = new TamGiac(3, 4, 5);
            tg1.Xuat();

            Hinh tg2 = new TamGiac();
            tg2.Xuat();
        }
    }
}