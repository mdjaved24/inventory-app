using Npgsql;

namespace InventoryWebApp.Helpers
{
    public class AuthService
    {
        public string Login(string username, string password)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                string query = "SELECT role FROM users WHERE username=@u AND password=@p";

                var cmd = new NpgsqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                var result = cmd.ExecuteScalar();

                return result?.ToString(); // returns role or null
            }
        }
    }
}