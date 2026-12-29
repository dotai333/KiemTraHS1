using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLBanSach
{
    public partial class QTSach : System.Web.UI.Page
    {
        private string TuKhoa
        {
            get => ViewState["TuKhoa"] as string ?? string.Empty;
            set => ViewState["TuKhoa"] = value;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TuKhoa = string.Empty;
                ApDungBoLoc();
            }
            else
            {
                sqlSach.SelectParameters["TenSach"].DefaultValue = TuKhoa;
            }
        }

        protected void btTraCuu_Click(object sender, EventArgs e)
        {
            TuKhoa = txtTen.Text.Trim();
            GridView1.PageIndex = 0;
            GridView1.EditIndex = -1;
            ApDungBoLoc();
            GridView1.DataBind();
        }
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            ApDungBoLoc();
            GridView1.DataBind();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            ApDungBoLoc();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            ApDungBoLoc();
            GridView1.DataBind();
        }

        protected void GridView1_RowDeleted(object sender, GridViewDeletedEventArgs e)
        {
            ApDungBoLoc();
            GridView1.DataBind();

            if (GridView1.Rows.Count == 0 && GridView1.PageIndex > 0)
            {
                GridView1.PageIndex -= 1;
                GridView1.DataBind();
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            ApDungBoLoc();
            GridView1.DataBind();
        }

        private void ApDungBoLoc()
        {
            txtTen.Text = TuKhoa;
            sqlSach.SelectParameters["TenSach"].DefaultValue = TuKhoa;
        }

    }
}