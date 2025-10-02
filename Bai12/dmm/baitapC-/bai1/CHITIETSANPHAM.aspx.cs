using bai1.App_Code;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace bai1
{
    public partial class CHITIETSANPHAM : System.Web.UI.Page
    {
        DataTable tbSANPHAM;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)   // CHỈ chạy khi lần đầu load trang
            {
                XULYDULIEU xuly = new XULYDULIEU();
                string masanpham = Request.QueryString.Get("MASANPHAM");
                SqlParameter[] pr = new SqlParameter[1];
                pr[0] = new SqlParameter("@MASANPHAM", masanpham);
                tbSANPHAM = xuly.getTable("psGetTableSANPHAM", pr);
                this.Repeater1.DataSource = tbSANPHAM;
                this.Repeater1.DataBind();

                // Lưu lại vào ViewState để dùng lại ở postback
                ViewState["tbSANPHAM"] = tbSANPHAM;
            }
            else
            {
                // Lấy lại từ ViewState
                tbSANPHAM = ViewState["tbSANPHAM"] as DataTable;
            }
        }

        protected void ImageCart_Click(object sender, ImageClickEventArgs e)
        {
            // Nếu chưa login thì bắt đăng nhập
            if (Session["LOGIN"] == null)
            {
                Response.Redirect("pageLOGIN.aspx");
                return;
            }

            // Lấy MASANPHAM từ CommandArgument
            ImageButton btn = (ImageButton)sender;
            string masanpham = btn.CommandArgument;

            // Lấy giỏ hàng từ Session hoặc tạo mới
            App_Code.CART cart = Session["CART"] != null
                ? (App_Code.CART)Session["CART"]
                : new App_Code.CART();

            // Lấy dữ liệu sản phẩm từ DB
            XULYDULIEU xuly = new XULYDULIEU();
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@MASANPHAM", masanpham);
            DataTable tbSANPHAM = xuly.getTable("psGetTableSANPHAM", pr);

            if (tbSANPHAM.Rows.Count > 0)
            {
                DataRow row = tbSANPHAM.Rows[0];
                string tensanpham = row["TENSANPHAM"].ToString();
                double dongia = Convert.ToDouble(row["DONGIA"]);
                string hinhanh = row["HINHANH"].ToString();
                string mota = row["MOTA"].ToString();

                // Thêm vào giỏ
                cart.AddCart(masanpham, tensanpham, hinhanh, 1, dongia);

                // Lưu giỏ hàng vào Session
                Session["CART"] = cart;
            }

            // Chuyển đến trang giỏ hàng
            Response.Redirect("pageGIOHANG.aspx");
        }
    }
}