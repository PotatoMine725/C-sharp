using System.Data;
using System.Data.SqlClient;
//using Microsoft.Data.SqlClient;
namespace Bai9
{
    public class Program
    {
        static void Main(string[] args)
        {
           ADONET ado = new ADONET();
            string SQL;
            SQL = "INSERT INTO NhanVien(maNV, tenNV, SDT) VALUES(N'NV100100', N'Nguyen Van D', 0909909999)";
            int k = ado.thucthiSQL(SQL);
            SQL = "SELECT * FROM NhanVien";
            DataTable dt = ado.Bang(SQL);
            foreach (DataRow r in dt.Rows)
            {
                Console.WriteLine("{0} {1} {2}", r[0], r[1], r[2]);
            }
        }
    }
}