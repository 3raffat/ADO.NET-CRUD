using ADO.NET_CRUD_.Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ADO.NET_CRUD_.Example
{
    public class InsertRow
    {
        public static void Execute(SqlConnection connection)
        {
            var walletToInsert = new Wallet
            {
                Holder = "mhmd.3rafat",
                Balance = 1000.00m
            };

            var sqlQuery = "INSERT INTO Wallets (Holder, Balance) VALUES (@Holder, @Balance)";

            SqlParameter holderParameter = new()
            {
                ParameterName = "@Holder",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                Value = walletToInsert.Holder,
            };

            SqlParameter balanceParameter = new()
            {
                ParameterName = "@Balance",
                SqlDbType = SqlDbType.Decimal,
                Direction = ParameterDirection.Input,
                Value = walletToInsert.Balance,
            };

            SqlCommand command = new SqlCommand(sqlQuery, connection)
            {
               CommandType = CommandType.Text,
               Parameters =
               {
                   holderParameter,
                   balanceParameter
               }
            };

            connection.Open();

            if (command.ExecuteNonQuery() > 0)
            {
                Console.WriteLine($"wallet for {walletToInsert.Holder} added successully");
            }
            else
            {
                Console.WriteLine($"ERROR: wallet for {walletToInsert.Holder} was not added");
            }

            connection.Close();


        }
    }
}
