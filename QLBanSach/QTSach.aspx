<%@ Page Title="" Language="C#" MasterPageFile="~/Layout.Master" AutoEventWireup="true" CodeBehind="QTSach.aspx.cs" Inherits="QLBanSach.QTSach" %>
<asp:Content ID="Content1" ContentPlaceHolderID="NoiDung" runat="server">
     <h2>TRANG QUẢN TRỊ SÁCH</h2>
     <hr />   
     <div class="row mb-2">
         <div class="col-md-6">
              <div class="form-inline">
                   Tựa sách <asp:TextBox ID="txtTen" runat="server" placeholder="Nhập tựa sách cần tìm" CssClass="form-control ml-2" Width="300"></asp:TextBox>
                  <asp:Button ID="btTraCuu" runat="server" Text="Tra cứu" CssClass="btn btn-info ml-2" OnClick="btTraCuu_Click" />                 
              </div>
         </div>
        <div class="col-md-6 text-right">
             <a href="ThemSach.aspx" class="btn btn-success">Thêm sách mới</a>
        </div>
    </div> 

    <div class="row">
        <div class="col-md-12">
             <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CellPadding="4"
                 DataKeyNames="MaSach" DataSourceID="sqlSach" ForeColor="#333333" GridLines="None"
                 Width="100%" AllowPaging="True" PageSize="4"
                 OnRowEditing="GridView1_RowEditing"
                 OnRowUpdating="GridView1_RowUpdating"
                 OnRowCancelingEdit="GridView1_RowCancelingEdit"
                 OnRowDeleted="GridView1_RowDeleted"
                 OnPageIndexChanging="GridView1_PageIndexChanging">
                 <AlternatingRowStyle BackColor="White" />
                 <Columns>
                     <asp:BoundField DataField="TenSach" HeaderText="Tựa Sách" SortExpression="TenSach" />
                     <asp:ImageField DataImageUrlField="Hinh" DataImageUrlFormatString="~/Bia_sach/{0}" HeaderText="Hình" ReadOnly="True">
                         <ControlStyle Height="140px" Width="140px" />
                     </asp:ImageField>
                     <asp:BoundField DataField="Dongia" HeaderText="Đơn Giá" SortExpression="Dongia" />
                     <asp:CheckBoxField DataField="KhuyenMai" HeaderText="Khuyến Mãi" SortExpression="KhuyenMai" />
                     <asp:TemplateField HeaderText="Thao Tác">
                         <ItemTemplate>
                             <asp:Button ID="btSua" runat="server" Text="Sửa" CommandName="Edit" />
                             <asp:Button ID="btXoa" runat="server" Text="Xoá" CommandName="Delete" OnClientClick="return confirm('Bạn có muốn xoá sách này không?');" />
                         </ItemTemplate>
                         <EditItemTemplate>
                             <asp:Button ID="btGhi" runat="server" Text="Cập Nhật" CommandName="Update" />
                             <asp:Button ID="btKhong" runat="server" Text="Quay Lại" CommandName="Cancel" />
                         </EditItemTemplate>
                     </asp:TemplateField>
                 </Columns>
                 <EditRowStyle BackColor="#2461BF" />
                 <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                 <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                 <PagerStyle CssClass="pager-sach" HorizontalAlign="Center" />
                 <RowStyle BackColor="#EFF3FB" />
                 <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                 <SortedAscendingCellStyle BackColor="#F5F7FB" />
                 <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                 <SortedDescendingCellStyle BackColor="#E9EBEF" />
                 <SortedDescendingHeaderStyle BackColor="#4870BE" />
             </asp:GridView>

             <asp:SqlDataSource ID="sqlSach" runat="server" ConnectionString="<%$ ConnectionStrings:BanSachDBConnectionString %>"
                 SelectCommand="SELECT [MaSach], [TenSach], [Dongia], [Hinh], [KhuyenMai] FROM [Sach] WHERE (@TenSach = '' OR [TenSach] LIKE '%' + @TenSach + '%')"
                 UpdateCommand="UPDATE [Sach] SET [TenSach] = @TenSach, [Dongia] = @Dongia, [KhuyenMai] = @KhuyenMai WHERE [MaSach] = @MaSach"
                 DeleteCommand="DELETE FROM [Sach] WHERE [MaSach] = @MaSach">
                 <SelectParameters>
                     <asp:Parameter Name="TenSach" Type="String" DefaultValue="" ConvertEmptyStringToNull="False" />
                 </SelectParameters>
                 <UpdateParameters>
                     <asp:Parameter Name="TenSach" Type="String" />
                     <asp:Parameter Name="Dongia" Type="Decimal" />
                     <asp:Parameter Name="KhuyenMai" Type="Boolean" />
                     <asp:Parameter Name="MaSach" Type="Int32" />
                 </UpdateParameters>
                 <DeleteParameters>
                     <asp:Parameter Name="MaSach" Type="Int32" />
                 </DeleteParameters>
             </asp:SqlDataSource>
        </div>
    </div>
</asp:Content>