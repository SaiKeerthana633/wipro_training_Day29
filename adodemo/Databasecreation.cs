using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
public class Databasecreation
{
    static void main8(string[] args)
    {
        DataTable t1 = new DataTable("Employee");
        t1.Columns.Add("Empid", typeof(int));
        t1.Columns.Add("Empname", typeof(string));
        t1.Rows.Add(1, "sai");
        t1.Rows.Add(2, "Akhile");
        DataTable t2 = new DataTable("Student");
        t2.Columns.Add("rln", typeof(int));
        t2.Columns.Add("stname", typeof(string));
        t2.Columns.Add("marks", typeof(int));

        t2.Rows.Add(1, "jaya", 500);
        t2.Rows.Add(2, "himaja", 356);
        t2.Rows.Add(3, "bhavana", 450);

        DataSet ds = new DataSet();
        ds.Tables.Add(t1);
        ds.Tables.Add(t2);
        foreach (DataTable t in ds.Tables)
        {
            Console.WriteLine($"---Table: {t.TableName}---");
            foreach (DataColumn column in t.Columns)
            {
                Console.Write($"{column.ColumnName}\t");
            }
            Console.WriteLine();
            foreach (DataRow row in t.Rows)
            {
                foreach (var item in row.ItemArray)
                {
                    Console.Write($"{item}\t");
                }
                Console.WriteLine();
            }
        }

    }
}