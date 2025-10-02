using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Web; 
using bai1.Admin; 
using System.Web.UI.WebControls; 
using System.Web.UI; 
using bai1.Admin.PROCESSDATA; 

namespace bai1.Admin.BUSINESSLOGIC
{
    public class QUANLYSANPHAM_BUSINESSLOGIC
    {
        QUANLYSANPHAM_PROCESSDATA processdata;
        Page pageSANPHAM;

        public QUANLYSANPHAM_BUSINESSLOGIC(Page page)
        {
            pageSANPHAM = page;
            processdata = new QUANLYSANPHAM_PROCESSDATA();
        }

        public void SetValueDropDownlistDanhMuc()
        {
            DropDownList drp = (DropDownList)pageSANPHAM.FindControl("drpDANHMUC");
            drp.DataSource = processdata.getTableDanhmuc();
            drp.DataTextField = "TENDANHMUC";
            drp.DataValueField = "MADANHMUC";
            drp.DataBind();
        }

        public void SetValueGridViewSanPham()
        {
            GridView grv = (GridView)pageSANPHAM.FindControl("grvSANPHAM");
            grv.DataSource = processdata.getTableSanPham();
            grv.DataBind();
        }
        public string UploadAnh()
        {
            FileUpload fileupload = (FileUpload)pageSANPHAM.FindControl("fileANHSANPHAM");
            if (fileupload.HasFile)
            {
                string fileName = fileupload.FileName;
                string savePath = pageSANPHAM.Server.MapPath("\\IMAGES\\") + fileName;
                fileupload.SaveAs(savePath);
                return fileName;
            }
            return null;
        }
        public int InsertRecordSanPham()
        {
            string fileimg = UploadAnh();

            DropDownList drd = (DropDownList)pageSANPHAM.FindControl("drpDANHMUC");
            object madanhmuc = drd.SelectedValue;

            object tensp = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text;
            object mota = ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text;
            object soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text;
            object gia = ((TextBox)pageSANPHAM.FindControl("txtGIA")).Text;

            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("@TENSANPHAM", tensp);
            list.Add("@SOLUONG", soluong);
            list.Add("@GIA", gia);
            list.Add("@MOTA", mota);
            list.Add("@MADANHMUC", madanhmuc);
            list.Add("@ANHSANPHAM", fileimg);

            int k = processdata.InsertRecord(list);
            return k;
        }
        public int UpdateRecordSanPham()
        {
            string fileimg = UploadAnh();
            object masp = ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text;
            DropDownList drd = (DropDownList)pageSANPHAM.FindControl("drpDANHMUC");
            object madanhmuc = drd.SelectedValue;
            object tensp = ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text;
            object mota = ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text;
            object soluong = ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text;
            object gia = ((TextBox)pageSANPHAM.FindControl("txtGIA")).Text;
            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("@MASANPHAM", masp);
            list.Add("@TENSANPHAM", tensp);
            list.Add("@SOLUONG", soluong);
            list.Add("@GIA", gia);
            list.Add("@MOTA", mota);
            list.Add("@MADANHMUC", madanhmuc);
            list.Add("@ANHSANPHAM", fileimg);
            int k = processdata.UpdateRecord(list);
            return k;
        }
        public int DeleteRecordSanPham()
        {
            object masp = ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text;
            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("@MASANPHAM", masp);
            int k = processdata.DeleteRecord(list);
            return k;
        }
        public void CLearForm()
        {
            ((TextBox)pageSANPHAM.FindControl("txtMASANPHAM")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtTENSANPHAM")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtMOTA")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtSOLUONG")).Text = "";
            ((TextBox)pageSANPHAM.FindControl("txtGIA")).Text = "";
        }
    }
}