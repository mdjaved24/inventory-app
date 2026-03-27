using System;

namespace InventoryManagement.Pages
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            else
            {
                lblUser.Text = "Welcome, " + Session["user"];
            }
        }

        protected void GoInventory(object sender, EventArgs e)
        {
            Response.Redirect("Inventory.aspx");
        }

        protected void Logout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx");
        }
    }
}