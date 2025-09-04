using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Mang1Chieu
    {
        static int[] M;
        static int N;
        static void Nhap()
        {
            for (int i = 0; i < M.Length; i++)
            {
                Console.WriteLine("M[" + i + "]=");
                M[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        static void Xuat()
        {
            Console.WriteLine("Mang M");
            for (int i = 0; i < M.Length; i++)
            {
                Console.WriteLine("M[{0}]={1}", i, M[i]);
            }
        }
        static void Sapxep()
        {
            for (int i = 0; i < M.Length; i++)
                for (int j = 0; j < M.Length - 1; j++)
                    if (M[j] > M[j + 1])
                    {
                        int tam = M[j];
                        M[j] = M[j + 1];
                        M[j + 1] = tam;
                    }

        }
        static void Tim(int x)
        {
            bool found = false;
            for (int i = 0; i < M.Length && !found; i++)
            {
                if (M[i] == x)
                {
                    found = true;
                    break;
                }
            }
            if (found)
                Console.WriteLine("Phan tu x={0} co trong mang", x);
            else
                Console.WriteLine("Phan tu x={0} khong co trong mang", x);
        }
        static void TimSoLanXuathien(int x)
        {
            int count = 0;
            for (int i = 0; i < M.Length; i++)
            {
                if (M[i] == x)
                {
                    count++;
                }
            }
            Console.WriteLine("So lan xuat hien cua phan tu x={0} trong mang", x, count);
        }
        static void Xoa(int x)
        {
            for (int i = 0; i < M.Length; i++)
                if (M[i] == x)
                    for (int j = i; j < M.Length - 1; j++)
                        M[j] = M[j + 1];

            N--;

        }
        public static void Run(string[] args)
        {
            Console.WriteLine("Nhap so phan tu cua mang M");
            N = Convert.ToInt32(Console.ReadLine());
            M = new int[N];
            Nhap();
            Xuat();
            Sapxep();
            Xuat();
            Console.WriteLine("Nhap  phan tu x can tim trong mang M");
            int x = Convert.ToInt32(Console.ReadLine());
            Tim(x);

            Console.ReadKey();
        }
    }
}
