using Npgsql;
using System.Configuration;

namespace InventoryWebApp.Helpers
{
    public class DbHelper
    {
        public static NpgsqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["PostgresConn"].ConnectionString;
            return new NpgsqlConnection(connStr);
        }
    }
}