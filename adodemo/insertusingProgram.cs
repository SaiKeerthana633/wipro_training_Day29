using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
class InsertusingProgram
{
    static void Main2(string[] args)
    {
        string connectionString = @"Data Source=DESKTOP-UE5M9OL\SQLEXPRESS;Initial Catalog=customer;TrustServerCertificate=True;Integrated Security=True";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
             SqlCommand cmd = new SqlCommand("insert into cus1 values(5,'AC', 3000000)", connection);

            int rowdAffected = cmd.ExecuteNonQuery();
            Console.WriteLine($"(rowAffected) row(s) inserted successfully.");

        }

    }
}
