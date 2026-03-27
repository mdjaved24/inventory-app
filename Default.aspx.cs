using System;
using System.Web.UI;
using Npgsql;
using InventoryWebApp.Helpers;

namespace InventoryManagement   // MUST MATCH .aspx
{
    public partial class _Default : Page   // MUST inherit Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TestDatabaseConnection();
            }
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    Response.Write("✅ DB Connected <br/>");

                    var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM users", conn);
                    var count = cmd.ExecuteScalar();

                    Response.Write("Users Count: " + count);
                }
            }
            catch (Exception ex)
            {
                Response.Write("❌ Error: " + ex.Message);
            }
        }
    }
}