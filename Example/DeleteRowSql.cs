using Microsoft.Data.SqlClient;
using System.Data;

namespace ADO.NET_CRUD_.Example
{
    public class DeleteRowSql
    {
        public static void Execute(SqlConnection connection)
        {

            var sqlQuery = "DELETE FROM Wallets WHERE Id = @Id";

            SqlParameter idParameter = new()
            {
                ParameterName = "@Id",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Input,
                Value = 1,
            };




            SqlCommand command = new SqlCommand(sqlQuery, connection)
            {
                CommandType = CommandType.Text,
                Parameters =
               {
                   idParameter
               }
            };

            connection.Open();

            if (command.ExecuteNonQuery() > 0)
            {
                Console.WriteLine($"wallet deleted successully");
            }
            else
            {
                Console.WriteLine($"ERROR: wallet not delete");
            }

            connection.Close();
        }
    }
}
