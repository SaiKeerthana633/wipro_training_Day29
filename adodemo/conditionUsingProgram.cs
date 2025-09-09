using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
namespace conditionusingprogram
{
    public class conditionusingProgram
    {
        static void main3(string[] args)
        {
            string connectionString = @"Data Source=DESKTOP-UE5M9OL\SQLEXPRESS;Initial Catalog=customer;TrustServerCertificate=True;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("select * from cus1 where prices>=50000", connection);
                // SqlCommand cmd = new SqlCommand("insert into dbo.cus1 values(5,'AC', 30000)", connection);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    Console.WriteLine($"ID: {reader["customerid"]}, Name: {reader["proname"]}, price:{reader["prices"]}");

                }

            }

        }
    }
}