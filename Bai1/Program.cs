class Bai1
{
    static int Add(int a, int b)
    {
        return a + b;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Chào mừng bạn đến với chương trình C#!");
        int result;
        int x, y;
        Console.Write("Nhập số thứ nhất: ");
        x = Convert.ToInt32(Console.ReadLine());
        Console.Write("Nhập số thứ hai: ");
        y = Convert.ToInt32(Console.ReadLine());
        result = Add(x, y);
        Console.WriteLine($"Kết quả của phép cộng là: {result}");
        Console.WriteLine("Chương trình đã kết thúc.");
    }
 }
