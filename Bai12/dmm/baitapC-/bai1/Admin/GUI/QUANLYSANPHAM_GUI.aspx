<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QUANLYSANPHAM_GUI.aspx.cs" Inherits="bai1.Admin.GUI.QUANLYSANPHAM_GUI" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 391px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
    <table style="width:100%;">
        <tr>
            <td class="auto-style1">Mã danh mục</td>
            <td>
                <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="drpDANHMUC">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="auto-style1">Mã sản phẩm</td>
            <td>
                <asp:TextBox ID="txtMASANPHAM" runat="server"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="auto-style1">Tên sản phẩm</td>
            <td>
                <asp:TextBox ID="txtTENSANPHAM" runat="server"></asp:TextBox>
            </td>
        </tr>
       <tr>
           <td class="auto-style1">Đơn giá</td>
           <td>
               <asp:TextBox ID="txtDONGIA" runat="server"></asp:TextBox>
           </td>
       </tr>
       <tr>
           <td class="auto-style1">Số lượng</td>
           <td>
               <asp:TextBox ID="txtSOLUONG" runat="server"></asp:TextBox>
           </td>
       </tr>
       <tr>
           <td class="auto-style1">Upload ảnh</td>
           <td>
               <asp:FileUpload ID="FileANHSANPHAM" runat="server" />
           </td>
       </tr>
    </table>
        <asp:TextBox ID="txtMOTA" runat="server" Height="83px" Width="1352px"></asp:TextBox>
        <asp:Button ID="btnInsert" runat="server" Text="Thêm" Width="72px" />
        <asp:Button ID="btnDelete" runat="server" Text="Xóa" Width="77px" />
        <asp:Button ID="btnUpdate" runat="server" Text="Sửa" Width="74px" />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="MASANPHAM" DataSourceID="SqlDataSource1" Width="1352px">
            <Columns>
                <asp:BoundField DataField="MASANPHAM" HeaderText="Mã Sản Phẩm" InsertVisible="False" ReadOnly="True" SortExpression="MASANPHAM" />
                <asp:BoundField DataField="TENSANPHAM" HeaderText="Tên Sản Phẩm" SortExpression="TENSANPHAM" />
                <asp:BoundField DataField="DONGIA" HeaderText="Đơn Giá" SortExpression="DONGIA" />
                <asp:BoundField DataField="SOLUONG" HeaderText="Số Lượng" SortExpression="SOLUONG" />
                <asp:BoundField DataField="HINHANH" HeaderText="Hình Ảnh" SortExpression="HINHANH" />
                <asp:BoundField DataField="MOTA" HeaderText="Mô Tả" SortExpression="MOTA" />
                <asp:BoundField DataField="MADANHMUC" HeaderText="Mã Danh Mục" SortExpression="MADANHMUC" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:dbQUANLYBANHANGConnectionString %>" SelectCommand="SELECT * FROM [tbSANPHAM]"></asp:SqlDataSource>
    </form>
</body>
</html>
