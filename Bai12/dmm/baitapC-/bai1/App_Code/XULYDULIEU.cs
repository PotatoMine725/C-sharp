using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace bai1.App_Code
{
    public class XULYDULIEU
    {
        private SqlConnection con;

        public XULYDULIEU()
        {
            con = new SqlConnection();
            // TODO: thay chuỗi kết nối thực tế vào đây
            con.ConnectionString = @"Data Source=Potato;Initial Catalog=dbQUANLYBANHANG;Integrated Security=True";
        }

        private void MoKetNoi()
        {
            if (con.State == ConnectionState.Closed)
                con.Open();
        }

        private void DongKetNoi()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }

        public DataTable getTable(string SQL)
        {
            DataTable tb = null;
            try
            {
                MoKetNoi();
                SqlDataAdapter adp = new SqlDataAdapter(SQL, con);
                tb = new DataTable();
                adp.Fill(tb);
            }
            catch (Exception ex)
            {
                // Có thể log lỗi nếu cần
            }
            finally
            {
                DongKetNoi();
            }
            return tb;
        }

        public DataTable getTable(string nameprocedurce, SqlParameter[] pr)
        {
            DataTable tb = null;
            try
            {
                MoKetNoi();
                tb = new DataTable();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = con,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = nameprocedurce
                };
                if (pr != null)
                    cmd.Parameters.AddRange(pr);

                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                adp.Fill(tb);
            }
            catch (Exception ex)
            {
                // Có thể log lỗi nếu cần
            }
            finally
            {
                DongKetNoi();
            }
            return tb;
        }

        public void getDataSet(ref DataSet ds, string SQL)
        {
            ds.Tables.Add(getTable(SQL));
        }

        public void getDataSet(ref DataSet ds, string nameprocedurce, SqlParameter[] pr)
        {
            ds.Tables.Add(getTable(nameprocedurce, pr));
        }

        /// <summary>
        /// Đối tượng command thực thi lệnh SQL
        /// </summary>
        /// <param name="SQL">SQL: insert, update, delete</param>
        /// <returns>Kết quả (<>0: thành công, =0: lỗi khi thực thi)</returns>
        public int ExeCute(string SQL)
        {
            int k = 0;
            try
            {
                MoKetNoi();
                SqlCommand cmd = new SqlCommand(SQL, con);
                k = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Có thể log lỗi nếu cần
            }
            finally
            {
                DongKetNoi();
            }
            return k;
        }

        public int ExeCute(string nameprocedurce, SqlParameter[] pr)
        {
            int k = 0;
            try
            {
                MoKetNoi();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = con,
                    CommandType = CommandType.StoredProcedure,
                    CommandText = nameprocedurce
                };
                if (pr != null)
                    cmd.Parameters.AddRange(pr);

                k = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Có thể log lỗi nếu cần
            }
            finally
            {
                DongKetNoi();
            }
            return k;
        }
    }
}
