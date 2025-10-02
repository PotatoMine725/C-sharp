using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Bai4 {
    class Program {
        static void Main(string[] args)
        {
            Console.Write("Moi chon bai tap: ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.WriteLine("Vui long nhap so nguyen!");
                return;
            }
            switch (n)
            {
                case 1:
                    Mang1Chieu.Run(args);
                    break;
                case 2:
                    Mang2Chieu.Run(args);
                    break;
                case 3:
                    JaggedArray.Run(args);
                    break;
                case 4:
                    Collections.Run(args);
                    break;
                case 5:
                    StructDemo.Main(args);
                    break;
                default:
                    Console.WriteLine("Khong co bai tap nay!");
                    break;
            }
        }

    }
}
