using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using bai1.App_Code;

namespace bai1
{
	public partial class Danhsachsanpham : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			XULYDULIEU xuly = new XULYDULIEU();

            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@MASANPHAM", DBNull.Value);
            string madm = Request.QueryString.Get("MADANHMUC");
            string sql = "select * from tbSANPHAM WHERE MADANHMUC= " + madm;



   //         String madanhmuc = Request.QueryString["MADANHMUC"];
			//String SQL = "SELECT * FROM tbSANPHAM where MADANHMUC=" + madanhmuc;

            this.DataList1.RepeatColumns = 3;
            this.DataList1.DataSource = xuly.getTable(sql);
            this.DataList1.DataSource = xuly.getTable("psGetTableSANPHAM", pr);
            this.DataList1.DataBind();

            //this.DataList1.RepeatColumns = 3;
            //this.DataList1.DataSource = xuly.getTable(sql);
            //this.DataList1.DataBind();
        }
    }
}