using System;
using InventoryWebApp.Helpers;

namespace InventoryManagement.Pages
{
    public partial class Inventory : System.Web.UI.Page
    {
        ProductService service = new ProductService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadProducts();
            }

            // 🔐 Role-based UI
            if (Session["role"]?.ToString() != "Admin")
            {
                btnAdd.Visible = false;
                gridProducts.Columns[3].Visible = false;
            }
        }

        protected void AddProduct_Click(object sender, EventArgs e)
        {
            service.AddProduct(txtName.Text, int.Parse(txtQty.Text));
            LoadProducts();
        }

        private void LoadProducts()
        {
            gridProducts.DataSource = service.GetProducts();
            gridProducts.DataBind();
        }

        protected void gridProducts_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gridProducts.EditIndex = e.NewEditIndex;
            LoadProducts();
        }

        protected void gridProducts_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gridProducts.EditIndex = -1;
            LoadProducts();
        }

        protected void gridProducts_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gridProducts.DataKeys[e.RowIndex].Value);

            string name = ((System.Web.UI.WebControls.TextBox)gridProducts.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            int qty = int.Parse(((System.Web.UI.WebControls.TextBox)gridProducts.Rows[e.RowIndex].Cells[2].Controls[0]).Text);

            service.UpdateProduct(id, name, qty);

            gridProducts.EditIndex = -1;
            LoadProducts();
        }

        protected void gridProducts_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gridProducts.DataKeys[e.RowIndex].Value);

            service.DeleteProduct(id);
            LoadProducts();
        }
    }
}