using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Mang2Chieu
    {
        public static void Run(string[] args)
        {
            int[,] M = { { 2, 4, 6 }, { 3, 5, 7 } };
            Console.WriteLine("Su dung lap for");
            for (int i = 0; i < M.GetLength(0); i++)
                for (int j = 0; j < M.GetLength(1); j++)
                    Console.WriteLine(i);

            Console.WriteLine("Su dung lap foreach");
            foreach (int value in M)
                Console.WriteLine(value);
            Console.ReadKey();
        }
    }
}
