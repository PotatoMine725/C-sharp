namespace Bai8
{
    internal class Program
    {
        static ListCandidate listCandidate;
        public static void Menu()
        {
            Console.Clear();
            Console.WriteLine("CAC CHUC NANG MENU");
            Console.WriteLine("1. Chuc nang nhap ung cu vien.");//chon 1 nhap ung cu vien
            Console.WriteLine("2. Chuc nang xuat ung cu vien.");//chon 2 xuat ung cu 
            Console.WriteLine("3. Tim ung cu vien.");//chon 3 tim ung cu vien 
            Console.WriteLine("4. Xoa ung cu vien.");//chon 4 xoa ung cu vien 
            Console.WriteLine("5. Thong ke.");//chon 5 thong ke 
            Console.WriteLine("6. Doc tep file .");//chon 5 doc tep file va nap vao danh sach
            Console.WriteLine("7. Ghi vao tep file .");//chon 6 ghi danh sach ung cu vien 
            Console.Write("chon chuc nang menu 1-6: ");
            int menuitem = Convert.ToUInt16(Console.ReadLine());
            switch (menuitem)
            {
                case 1:
                    listCandidate.Nhap();
                    break;
                case 2:
                    listCandidate.Xuat();
                    break;
                case 3:
                    listCandidate.TimKiem();
                    listCandidate.Xuat();
                    break;
                case 4:
                    listCandidate.Xoa();
                    break;
                case 5:
                    listCandidate.ThongKe();
                    break;
                case 6:
                    listCandidate.WRITE_Data();
                    break;
                case 7:
                    listCandidate.READ_Data();
                    break;
            }
        }
        static void Main(string[] args)
        {
            listCandidate = new ListCandidate();
            char c = 'y';
            while (c == 'y')
            {
                Menu();
                Console.Write("Nhap ky tu 'y' de tiep tuc va ky tu bat ky de thoat:");
                c = Console.ReadLine().ToLower().ToCharArray()[0];
            }//end while 
            Console.ReadKey();
        }
    }
}