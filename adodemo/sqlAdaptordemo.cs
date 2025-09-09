using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
class SqlAdaptordemo
{
    static void Main9(string[] args)
    {
         string connectionString = @"Data Source=DESKTOP-UE5M9OL\SQLEXPRESS;Initial Catalog=customer;TrustServerCertificate=True;Integrated Security=True";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string sql = "select * from cus1";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataSet ds = new DataSet();
                adapter.Fill(ds, "cus1");
                Console.WriteLine("customer Data");

                foreach (DataRow row in ds.Tables["cus1"].Rows)
                {
                    Console.WriteLine($"ID: {row["customerid"]},Name:{row["proname"]},price:{row["prices"]}");
                }
            }
            }
    }
}