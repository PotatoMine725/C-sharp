using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class ListCandidate : IFile
    {
        private Dictionary<String, Candidate> listStaff;
        public void READ_Data()
        {
            String fileName = Environment.CurrentDirectory + "\\QuanLyUngVien.txt";
            String[] AllLines = File.ReadAllLines(fileName);
            foreach (String line in AllLines)
            {
                string[] infoCandidate = line.Split(',');
                string StaffCode = infoCandidate[1];
                string HoTen = infoCandidate[2];
                DateTime NgSinh = DateTime.Parse(infoCandidate[3]);
                string DiaChi = infoCandidate[4];
                string QueQuan = infoCandidate[5];
                string SDT = infoCandidate[6];
                string Email = infoCandidate[7];
                Candidate candidate = null;
                if (infoCandidate[0] == "1")
                {
                    int ExpInYear = Int16.Parse(infoCandidate[8]);
                    String KyNang = infoCandidate[9];
                    String NoiLamViec = infoCandidate[10];
                    candidate = new Experience(StaffCode, HoTen, NgSinh, DiaChi, QueQuan, SDT, Email, ExpInYear, KyNang.Split(';'), NoiLamViec);
                }
                if (infoCandidate[0] == "2")
                {
                    int NamTotNghiep = Int16.Parse(infoCandidate[8]);
                    String XepLoai = infoCandidate[9];
                    String TruongTotNghiep = infoCandidate[10];
                    candidate = new Fresher(StaffCode, HoTen, NgSinh, DiaChi, QueQuan, SDT, Email, NamTotNghiep, XepLoai, TruongTotNghiep);
                }
                if (infoCandidate[0] == "3")
                {
                    int NamDuKienTN = Int16.Parse(infoCandidate[8]);
                    String ChuyenNganh = infoCandidate[9];
                    String HocKy = infoCandidate[10];
                    String Truong = infoCandidate[11];
                    candidate = new Intern(StaffCode, HoTen, NgSinh, DiaChi, QueQuan, SDT, Email, NamDuKienTN, ChuyenNganh, HocKy, Truong);
                }
                this.listStaff.Add(candidate.staffCode, candidate);
            }
        }
        public void WRITE_Data()
        {
            String fileName = Environment.CurrentDirectory + "\\QUANLYUNGCUVIEN.txt";
            StreamWriter write = new StreamWriter(fileName);
            foreach (Candidate candidate in this.listStaff.Values)
            {
                String infroCandidate = candidate.staffCode + "," + candidate.hoTen + "," + candidate.ngSinh + "," + candidate.diaChi + "," + candidate.queQuan + "," + candidate.sDT + "," + candidate.email;
                String infor = null;
                if (candidate is Experience)
                {
                    Experience exper = (Experience)candidate;
                    infor = exper.expInYear + "," + exper.kyNang + "," + exper.noiLamViec;
                    infroCandidate = "1," + infroCandidate + "," + infor;
                }
                else if (candidate is Fresher)
                {
                    Fresher fresh = (Fresher)candidate;
                    infor = fresh.namTotNghiep + "," + fresh.xepLoai + "," + fresh.truongTotNghiep;
                    infroCandidate = "2," + infroCandidate + "," + infor;
                }
                else if (candidate is Intern)
                {
                    Intern intern = (Intern)candidate;
                    infor = intern.namDuKienTN + "," + intern.chuyenNganh + "," + intern.hocKy + "," + intern.truong;
                    infroCandidate = "3," + infroCandidate + "," + infor;
                }
                write.WriteLine(infroCandidate);
            }
            write.Close();
        }
        public ListCandidate()
        {
            listStaff = new Dictionary<string, Candidate>();
        }
        public void Nhap()
        {
            char c = 'y';
            while (c == 'y')
            {
                Console.Write("Nhap ky tu 'E' EXPERIENCE  'F' FRESHER và 'I' INTERN: ");
                char type = Console.ReadLine().ToUpper().ToCharArray()[0];
                Candidate candidate = null;
                switch (type)
                {
                    case 'E':
                        candidate = new Experience();
                        break;
                    case 'F':
                        candidate = new Fresher();
                        break;
                    case 'I':
                        candidate = new Intern();
                        break;
                    default:
                        Console.Write("Nhap sai ky tu ");
                        break;
                }//end switch 
                candidate.Nhap();
                this.listStaff.Add(candidate.staffCode, candidate);
                Console.Write("Nhap ky tu 'y' de tiep tuc va phim bat ky de thoat:");
                c = Console.ReadLine().ToLower().ToCharArray()[0];
            }//end while
        }
        public void Xuat()
        {
            foreach (Candidate candidate in this.listStaff.Values)
            {
                candidate.Xuat();
                Console.WriteLine("--------------------------------------------------");
            }
        }
        public void TimKiem()
        {
            Console.Write("Nhap ky tu 'E' EXPERIENCE  'F' FRESHER và 'I' INTERN: ");
            char type = Console.ReadLine().ToUpper().ToCharArray()[0];
            Console.Write("Nhap ky tu can tim kiem: ");
            String key = Console.ReadLine().ToLower();
            foreach (Candidate candidate in this.listStaff.Values)
            {
                if ((type == 'E' && candidate is Experience) || (type == 'F' && candidate is Fresher) || (type == 'I' && candidate is Intern))
                {
                    if (candidate.hoTen.ToLower().Contains(key) || candidate.staffCode.ToLower().Contains(key))
                    {
                        candidate.Xuat();
                        Console.WriteLine("--------------------------------------------------");
                    }
                }
            }
        }
        public void Xoa ()
        {
            Console.Write("Nhap ma nhan vien can xoa: ");
            String staffCode = Console.ReadLine();
            if (this.listStaff.ContainsKey(staffCode))
            {
                this.listStaff.Remove(staffCode);
                Console.WriteLine("Xoa thanh cong");
            }
            else
            {
                Console.WriteLine("Khong tim thay ma nhan vien can xoa");
            }
        }

        public void ThongKe()
        {

            int countEXPERIENCE = 0;
            int countFRESHER = 0;
            int countINTERN = 0;
            foreach (Candidate candidate in listStaff.Values)
            {
                if (candidate is Experience)
                    countEXPERIENCE++;
                else if (candidate is Fresher)
                    countFRESHER++;
                else if (candidate is Intern)
                    countINTERN++;
            }
            Console.WriteLine("Tong so ung cu vien EXPERIENCE: {0}, FRESHER: {1}, INTERN: {2}",
                countEXPERIENCE, countFRESHER, countINTERN);
        }
    }
}
