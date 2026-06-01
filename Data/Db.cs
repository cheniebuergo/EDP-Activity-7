using MySql.Data.MySqlClient;

namespace RestaurantIS.Data
{
    public static class Db
    {
        private static readonly string connectionString =
            "server=localhost;database=mydb;uid=root;pwd=root;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}