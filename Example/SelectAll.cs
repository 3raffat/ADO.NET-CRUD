using ADO.NET_CRUD_.Entity;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ADO.NET_CRUD_.Example
{
    public class SelectAll
    {
        public static void Execute(SqlConnection connection)
        {
            var sqlQuery = "SELECT * FROM Wallets";

            SqlCommand command = new SqlCommand(sqlQuery, connection)
            {
                CommandType = CommandType.Text
            };

            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            Wallet wallet;

            while (reader.Read())
            {
                wallet = new Wallet
                {
                    Id = reader.GetInt32("Id"),
                    Holder = reader.GetString("Holder"),
                    Balance = reader.GetDecimal("Balance")
                };
                Console.WriteLine(wallet);
            }

            connection.Close();
        }
    }
}
