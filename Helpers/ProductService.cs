using Npgsql;
using System.Data;

namespace InventoryWebApp.Helpers
{
    public class ProductService
    {
        public void AddProduct(string name, int qty)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                var cmd = new NpgsqlCommand(
                    "INSERT INTO products(name, quantity) VALUES(@n, @q)", conn);

                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@q", qty);

                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetProducts()
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                var da = new NpgsqlDataAdapter("SELECT * FROM products", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public void UpdateProduct(int id, string name, int qty)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                var cmd = new NpgsqlCommand(
                    "UPDATE products SET name=@n, quantity=@q WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int id)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();

                var cmd = new NpgsqlCommand(
                    "DELETE FROM products WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}