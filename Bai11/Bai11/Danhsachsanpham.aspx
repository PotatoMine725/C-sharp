<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageUser.Master" AutoEventWireup="true" CodeBehind="Danhsachsanpham.aspx.cs" Inherits="bai1.Danhsachsanpham" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="center_content">
        <div class="center_title_bar">Latest Products</div>
        <div class="prod_box">
            <div class="top_prod_box"></div>
            <div class="center_prod_box">
                <div class="product_title"><a href="details.html">Motorola 156 MX-VL</a></div>
                <div class="product_img"><a href="details.html"><img src="images/laptop.gif" alt="" border="0"
                />
                    
                    
                        <div class="center_content">
                            <div class="center_title_bar">Latest Products</div>
                    <asp:DataList ID="DataList1" runat="server">
                        <ItemTemplate>
                            <div class="prod_box">
                                <div class="top_prod_box"></div>
                                <div class="center_prod_box">
                                    <div class="product_title"><a href="">TÊN SẢN PHẨM</a></div>
                                    <div class="product_img"><a href=""><img src="images/HÌNH ẢNH" alt="" border="0"
                                    width="100px" height="100px" /></a></div>
                                    <div class="prod_price"><span class="reduce">ĐƠN GIÁ</span> <span
                                    class="price">270$</span></div>
                                </div>
                                <div class="bottom_prod_box"></div>
                                <div class="prod_details_tab"> <a href="#" title="header=[Add to cart] body=[&nbsp;]
                                fade=[on]"><img src="images/cart.gif" alt="" border="0" class="left_bt" /></a>
                                <a href="#" title="header=[Specials] body=[&nbsp;] fade=[on]">
                                <img src="images/favs.gif" alt="" border="0" class="left_bt" /></a> <a href="#"
                                title="header=[Gifts] body=[&nbsp;] fade=[on]"><img src="images/favorites.gif" alt="" border="0"
                                class="left_bt" /></a> <a href="details.html" class="prod_details">details</a> </div>
                            </div>

                        </ItemTemplate>
                    </asp:DataList>
                        </div>



                    </a></div>
                <div class="prod_price"><span class="reduce">350$</span> <span class="price">270$</span></div>
            </div>
            <div class="bottom_prod_box"></div>
            <div class="prod_details_tab"> <a href="#" title="header=[Add to cart] body=[&nbsp;] fade=[on]"><imgsrc="images/cart.gif" alt="" border="0" class="left_bt" /></a> <a href="#" title="header=[Specials]
            body=[&nbsp;] fade=[on]"><img src="images/favs.gif" alt="" border="0" class="left_bt" /></a> <a
            href="#" title="header=[Gifts] body=[&nbsp;] fade=[on]"><img src="images/favorites.gif" alt=""
            border="0" class="left_bt" /></a> <a href="details.html" class="prod_details">details</a> </div>
        </div>
    </div>
</asp:Content>