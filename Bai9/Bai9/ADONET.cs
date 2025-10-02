using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
//using Microsoft.Data.SqlClient;

namespace Bai9
{
    internal class ADONET
    {
        SqlConnection con;

        public ADONET()
        {
            con = new SqlConnection();
            con.ConnectionString = @"Data Source=Potato;Initial Catalog=QLBH_2114;Integrated Security=True;";
        }
        public void MoKetNoi()
        {
            if (con.State == ConnectionState.Closed)
                con.Open();
        }
        public void DongKetNoi()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
        public DataTable Bang(string SQL) {
            try
            {
                this.MoKetNoi();
                DataTable tb = new DataTable();
                SqlDataAdapter adp = new SqlDataAdapter(SQL, con);
                adp.Fill(tb);
                return tb;
                this.DongKetNoi();
            }
            catch (SqlException ex) { }
            return null;
        }
        public int thucthiSQL(string SQL)
        {
            try
            {
                this.MoKetNoi();
                SqlCommand cmd = new SqlCommand(SQL, con);
                int kq = cmd.ExecuteNonQuery();
                this.DongKetNoi();
                return kq;
            }
            catch (SqlException ex) { }
            return 0;
        }
        public int thucthiProcedure(string Name)
        {
            try
            {
                this.MoKetNoi();
                SqlParameter[] pr = null;
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = Name;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;
                if (pr != null)
                    cmd.Parameters.AddRange(pr);
                int kq = cmd.ExecuteNonQuery();
                this.DongKetNoi();
            }
            catch (SqlException ex) { }            
            return 0;
        }
        public DataTable Bangps(string Name, SqlParameter[] pr)
        {
            try
            {
                this.MoKetNoi();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = Name;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = con;
                if (pr != null)
                    cmd.Parameters.AddRange(pr);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                adp.Fill(tb);
                this.DongKetNoi();
                return tb;
            }
            catch (SqlException ex)
            {
            }
            return null;
        }
    }
}
