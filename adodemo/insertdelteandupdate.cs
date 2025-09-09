
using System;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
class Insertdeleteupdate
{
    static void Main(string[] args)
    {
        string connectionString = @"Data Source=DESKTOP-UE5M9OL\SQLEXPRESS;Initial Catalog=customer;TrustServerCertificate=True;Integrated Security=True";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string sql = @"insert into cus1 values(6,'Fridge',60000);
                  update cus1 set proname='cooler' where customerid=2;
                  delete from cus1 where customerid=3;";
            using (SqlCommand command = new SqlCommand(sql,connection))
            {
               // connection.Open();
                // string sql = @"insert into cus1 values(6,'Fridge',60000);
                //       update cus1 set proname='cooler' where customerid=2;
                //       delete from cus1 where empid=3;";
                //   SqlCommand cmd = new SqlCommand("insert into cus1 values(5,'AC', 3000000)", connection);

                int rowdAffected = command.ExecuteNonQuery();
                Console.WriteLine($"(rowAffected) row(s) inserted successfully.");

            }

        }
    }
}
