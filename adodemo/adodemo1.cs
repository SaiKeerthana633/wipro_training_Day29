// See https://aka.ms/new-console-template for more information
using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
namespace adodemo1
{
    class adodemo1
    {
        //to get connection
        static void main7(string[] args)
        {
            string connectionString = @"Data Source=DESKTOP-UE5M9OL\SQLEXPRESS;Initial Catalog=customer;TrustServerCertificate=True;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                Console.WriteLine("connection");
                connection.Close();
                Console.WriteLine("Connection Closed");
            }

        }
    }
}