using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLBanSach
{
    public partial class ThemSach : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && string.IsNullOrEmpty(ddlChuDe.DataSourceID))
            {
                sqlChuDe.SelectCommand = "SELECT MaCD, TenCD FROM ChuDe";
                DataView dv = (DataView)sqlChuDe.Select(DataSourceSelectArguments.Empty);
                ddlChuDe.DataSource = dv;
                ddlChuDe.DataTextField = "TenCD";
                ddlChuDe.DataValueField = "MaCD";
                ddlChuDe.DataBind();
            }
        }

        protected void btXuLy_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!FHinh.HasFile)
            {
                ShowAlert("error", "Thất bại", "Ảnh bìa không được bỏ trống!");
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia) || donGia <= 0)
            {
                ShowAlert("error", "Thất bại", "Đơn giá phải là số lớn hơn 0!");
                return;
            }

            try
            {
                string tenFile = Path.GetFileName(FHinh.FileName);
                string thuMuc = Server.MapPath("~/Bia_sach/");
                Directory.CreateDirectory(thuMuc);
                FHinh.SaveAs(Path.Combine(thuMuc, tenFile));

                SetParam(sqlSach.InsertParameters, "TenSach", DbType.String, txtTen.Text.Trim());
                SetParam(sqlSach.InsertParameters, "Dongia", DbType.Decimal, donGia.ToString(System.Globalization.CultureInfo.InvariantCulture));
                SetParam(sqlSach.InsertParameters, "MaCD", DbType.Int32, ddlChuDe.SelectedValue);
                SetParam(sqlSach.InsertParameters, "Hinh", DbType.String, tenFile);
                SetParam(sqlSach.InsertParameters, "KhuyenMai", DbType.Boolean, chkKhuyenMai.Checked.ToString());
                SetParam(sqlSach.InsertParameters, "NgayCapNhat", DbType.DateTime, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                int rows = sqlSach.Insert();
                if (rows > 0)
                {
                    ShowAlert("success", "Thành công", "Thêm sách mới thành công!");
                    ResetForm();
                }
                else
                {
                    ShowAlert("error", "Thất bại", "Không thể thêm sách vào CSDL!");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("error", "Thất bại", "Lỗi: " + ex.Message.Replace("'", ""));
            }
        }

        private void SetParam(ParameterCollection parameters, string name, DbType type, string value)
        {
            Parameter p = parameters[name];
            if (p == null)
            {
                p = new Parameter(name, type);
                parameters.Add(p);
            }
            p.DefaultValue = value;
        }

        private void ResetForm()
        {
            txtTen.Text = string.Empty;
            txtDonGia.Text = string.Empty;
            chkKhuyenMai.Checked = false;
            if (ddlChuDe.Items.Count > 0)
                ddlChuDe.SelectedIndex = 0;
        }

        private void ShowAlert(string icon, string title, string text)
        {
            string script = $"Swal.fire({{ icon: '{icon}', title: '{title}', text: '{text}' }});";
            ClientScript.RegisterStartupScript(GetType(), Guid.NewGuid().ToString(), script, true);
        }
    }
}