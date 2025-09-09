// See https://aka.ms/new-console-template for more information
using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
// using System.Data.SqlClient;
// using Microsoft.Data.SqlClient;
namespace adodemo1
{
    class Program
    {
        static void main1(string[] args)
        {
            string connectionString =@"Data Source=DESKTOP-UE5M9OL\SQLEXPRESS;Initial Catalog=customer;TrustServerCertificate=True;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                  SqlCommand cmd = new SqlCommand("select * from cus1", connection);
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