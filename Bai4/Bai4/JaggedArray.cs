using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class JaggedArray
    {
        public static void Run(string[] args)
        {
            char[][] JG = new char[3][];
            JG[0] = new char[3] { 'a', 'b', 'c' };
            JG[1] = new char[1] { 'd' };
            JG[2] = new char[2] { 'e', 'f' };
            for (int i = 0; i < JG.Length; i++)
                for (int j = 0; j < JG[i].Length; j++)
                    Console.WriteLine(JG[i][j]);

            Console.WriteLine("\nSu dung foreach");

            foreach (char[] M in JG)
                foreach (char item in M)
                    Console.WriteLine(item);


            Console.ReadKey();
        }
    }
}
