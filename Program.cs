using ADO.NET_CRUD_.Example;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ADO.NET_CRUD_
{
    public class Program
    {
        static void Main(string[] args)
        {
           var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            SqlConnection connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));

            SelectAll.Execute(connection);
            //InsertRow.Execute(connection);
            //InsertStoredProcedure.Execute(connection);
            //UpdateRowSql.Execute(connection);
            //DeleteRowSql.Execute(connection);

            Console.ReadKey();
        }
    }
}