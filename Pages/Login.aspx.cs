using System;
using InventoryWebApp.Helpers;

namespace InventoryManagement.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Login_Click(object sender, EventArgs e)
        {
            AuthService auth = new AuthService();

            string role = auth.Login(txtUser.Text, txtPass.Text);

            if (role != null)
            {
                Session["user"] = txtUser.Text;
                Session["role"] = role;

                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMsg.Text = "Invalid username or password";
            }
        }
    }
}