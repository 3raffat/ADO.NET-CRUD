using ADO.NET_CRUD_.Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ADO.NET_CRUD_.Example
{
    public class UpdateRowSql
    {
        public static void Execute(SqlConnection connection)
        {

            var sqlQuery = "UPDATE Wallets set Holder=@Holder , Balance=@Balance WHERE Id = @Id";

            SqlParameter idParameter = new()
            {
                ParameterName = "@Id",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Input,
                Value = 1,
            };

            SqlParameter holderParameter = new()
            {
                ParameterName = "@Holder",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                Value = "mohammad arafat",
            };

            SqlParameter balanceParameter = new()
            {
                ParameterName = "@Balance",
                SqlDbType = SqlDbType.Decimal,
                Direction = ParameterDirection.Input,
                Value = 99,
            };

            SqlCommand command = new SqlCommand(sqlQuery, connection)
            {
                CommandType = CommandType.Text,
                Parameters =
               {
                   idParameter,
                   holderParameter,
                   balanceParameter
               }
            };

            connection.Open();

            if (command.ExecuteNonQuery() > 0)
            {
                Console.WriteLine($"wallet updated successully");
            }
            else
            {
                Console.WriteLine($"ERROR: wallet not update");
            }

            connection.Close();
        }
    }
}
