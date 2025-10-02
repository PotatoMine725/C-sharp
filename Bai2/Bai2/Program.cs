using System;

class Bai2
{
    static double Delta(int a, int b, int c, out double d)
    {
        d = 0; 

        if (a == 0)
        {
            Console.WriteLine("a cannot be zero");
            return double.NaN; 
        }
        else if (a < 0)
        {
            Console.WriteLine("a must be greater than 0");
            return double.NaN; 
        }
        else
        {
            d = b * b - 4 * a * c;
            return d;
        }
    }
    static void Main(string[] args)
    {
        Console.Write("Enter a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Enter b: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Enter c: ");
        int c = int.Parse(Console.ReadLine());
        double delta = Delta(a, b, c, out double d);
        if (!double.IsNaN(delta))
        {
            Console.WriteLine($"Delta is: {delta}");
            if (d < 0)
            {
                Console.WriteLine("The equation has no real roots.");
            }
            else if (d == 0)
            {
                double root = -b / (2.0 * a);
                Console.WriteLine($"The equation has one real root: x = {root}");
            }
            else
            {
                double root1 = (-b + Math.Sqrt(d)) / (2.0 * a);
                double root2 = (-b - Math.Sqrt(d)) / (2.0 * a);
                Console.WriteLine($"The equation has two real roots: x1 = {root1}, x2 = {root2}");
            }
        }
    }
}