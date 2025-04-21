//using System;
//using System.Collections.Generic;
//using Npgsql;


//class Program
//{
//    static void Main(string[] args)
//    {
//        //define connection string
//        string host = "localhost";
//        int port = 5432;
//        string database = "TestDatabase";
//        string username = "TestBruger";
//        string password = "1212";

//        string connString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";

//        //connect to the database
//        var conn = new NpgsqlConnection(connString);
//        conn.Open();

//        //insert into database

//        var cmd = new NpgsqlCommand("INSERT INTO test (name ) VALUES ('hello database')", conn);
//        cmd.ExecuteNonQuery();

//        //query database
//        cmd.CommandText = "SELECT id, name FROM test WHERE name=@name";
//        cmd.Parameters.AddWithValue("@name", "hello database");

//        //query n print database
//        var reader = cmd.ExecuteReader();
//        while (reader.Read())
//        {
//            //print content
//            Console.WriteLine($"ID: {reader["id"]}, Name = {reader["name"]}");

//            conn.Close();
//        }
//    }
//    public void AddZipRecord(string country, string city)
//    {
//        using var conn = new NpgsqlConnection(_connString);
//        conn.Open();

//        string query = "INSERT INTO zip (country, city) VALUES (@country, @city)";
//        using var cmd = new NpgsqlCommand(query, conn);
//        cmd.Parameters.AddWithValue("country", country);
//        cmd.Parameters.AddWithValue("city", city);

//        cmd.ExecuteNonQuery();
//    }

//}