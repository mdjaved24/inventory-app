using Npgsql;
using System.Configuration;

public class DbHelper
{
    public static NpgsqlConnection GetConnection()
    {
        string connStr = ConfigurationManager.ConnectionStrings["PostgresConn"].ConnectionString;
        return new NpgsqlConnection(connStr);
    }
}