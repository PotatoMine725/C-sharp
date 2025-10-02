using bai1.App_Code; // Ensure this namespace contains the definition for the CART class
using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace bai1
{
    public partial class pageGIOHANG : System.Web.UI.Page
    {
        // Hàm load giỏ hàng từ Session
        private void LoadCart()
        {
            if (Session["CART"] != null)
            {
                CART cart = (CART)Session["CART"];
                this.grvCART.DataSource = cart.LISTCARTS.Values.ToList();
                this.grvCART.DataBind();

                this.grvCART.FooterRow.Cells[1].Text = "Tổng tiền:";
                this.grvCART.FooterRow.Cells[2].Text = cart.TotalBill().ToString();
            }
        }

        // Sự kiện Page_Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LOGIN"] != null)
            {
                DataTable tbLogin = (DataTable)Session["LOGIN"];
                if (!IsPostBack && tbLogin.Rows.Count > 0)
                {
                    LoadCart();
                }
            }
            else {
                Response.Redirect("Danhsachsanpham.aspx");
            }
        }

        // Xử lý nút Xóa sản phẩm khỏi giỏ
        protected void btnDELETE_Click(object sender, EventArgs e)
        {
            CART cart = (CART)Session["CART"];
            foreach (GridViewRow row in grvCART.Rows)
            {
                CheckBox ckb = (CheckBox)row.FindControl("ckbREMOVEITEM");
                if (ckb.Checked)
                {
                    string masanpham = row.Cells[0].Text;
                    cart.RemoveCart(masanpham);
                }
            }
            Session["CART"] = cart;
            LoadCart();
        }
        protected void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            // Lấy giỏ hàng từ Session
            CART cart = (CART)Session["CART"];
            if (cart != null)
            {
                foreach (GridViewRow row in grvCART.Rows)
                {
                    CheckBox ckb = (CheckBox)row.FindControl("ckbREMOVEITEM");
                    if (ckb != null && ckb.Checked)
                    {
                        string masanpham = row.Cells[1].Text; // cột 1 là MASANPHAM
                        cart.RemoveCart(masanpham);
                    }
                }

                // Cập nhật lại Session và load lại giỏ hàng
                Session["CART"] = cart;
                LoadCart();
            }
        }
    }
}