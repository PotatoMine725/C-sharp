using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class StructDemo
    {
        struct hocsinh
        {
            public String mahocsinh;
            public String hoten;
            public DateTime ngaysinh;
            public Boolean gioitinh;
            public float diemtoan;
            public float diemly;
            public float diemhoa;
            public float tinhdiemTB()
            {
                return (diemtoan + diemly + diemhoa) / 3;
            }
            public void Nhap()
            {
                Console.Write("Nhap ma hoc sinh:");
                mahocsinh = Console.ReadLine();

                Console.Write("Nhap ho ten:");
                hoten = Console.ReadLine();
                Console.Write("Nhap gioi tinh (true Nam, false cho Nu):");
                gioitinh = Boolean.Parse(Console.ReadLine());
                Console.Write("Nhap ngay sinh:");
                ngaysinh = DateTime.Parse(Console.ReadLine());
                Console.Write("Nhap diem toan:");
                diemtoan = float.Parse(Console.ReadLine());
                Console.Write("Nhap diem ly:");
                diemly = float.Parse(Console.ReadLine());
                Console.Write("Nhap diem hoa:");
                diemhoa = float.Parse(Console.ReadLine());
            }
            public hocsinh(String ma, String ht, Boolean gt, DateTime ns, float dt, float dl, float dh)
            {
                mahocsinh = ma;
                hoten = ht;
                gioitinh = gt;
                ngaysinh = ns;
                diemtoan = dt;
                diemly = dl;
                diemhoa = dh;
            }
            public void xeploai()
            {
                float dtb = tinhdiemTB();
                if (dtb < 3)
                    Console.WriteLine("Kém");
                else if (dtb < 5)
                    Console.WriteLine("yếu");
                else if (dtb < 7)
                    Console.WriteLine("Trung bình");
                else if (dtb < 8)
                    Console.WriteLine("Khá");
                else
                    Console.WriteLine("Giỏi");
            }
            public void Xuat()
            {
                Console.WriteLine("Họ tên:" + hoten);
                if (gioitinh)
                    Console.WriteLine("Giới tính:Nam");
                else
                    Console.WriteLine("Giới tính:Nữ");
                Console.WriteLine("Ngày sinh:" + ngaysinh.ToString("dd/MM/yyyy"));
                Console.WriteLine("Điểm toán:" + diemtoan.ToString());
                Console.WriteLine("Điểm lý:" + diemly.ToString());
                Console.WriteLine("Điểm hóa:" + diemhoa.ToString());
                Console.WriteLine("Điểm trung bình:" + tinhdiemTB().ToString());
                xeploai();
            }

        }//end struct hocsinh 
        public static void Main(string[] args)
        {
            hocsinh hs;
            hs.mahocsinh = "hs01";
            hs.hoten = "Le Van A";
            hs.ngaysinh = DateTime.Parse("10/7/1999");
            hs.gioitinh = true;
            hs.diemtoan = 9.0f;
            hs.diemly = 5.5f;
            hs.diemhoa = 7.5f;
            hs.Xuat();

            hocsinh hs1 = new hocsinh("HS02", "Le B", false, DateTime.Parse("1/1/2002"), 3.5f, 4.2f, 5.1f);
            hs1.Xuat();

            hocsinh hs2 = new hocsinh();
            hs2.Nhap();

            //List<hocsinh> list_hocsinh = new List<hocsinh>(); 

            Dictionary<String, hocsinh> listDictionary = new Dictionary<string, hocsinh>();
            char t = 'y';
            while (t == 'y')
            {
                hocsinh HS = new hocsinh();
                HS.Nhap();
                listDictionary.Add(HS.mahocsinh, HS);
                Console.Write("Nhap ky tu Y/y de tiep tuc, phim bat ky de ket thuc");
                t = Console.ReadLine().ToLower().ToCharArray()[0];
            }

            Console.Write("Nhap ma hoc sinh can tim");
            String mahocsinh = Console.ReadLine();
            listDictionary[mahocsinh].Xuat();

            foreach (hocsinh HS in listDictionary.Values)
                HS.Xuat();

            Console.ReadKey();
        }
    }
}
