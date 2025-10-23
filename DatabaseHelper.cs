using Ado.Net_SQLite_Example;
using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SQLite;

namespace Ado.Net_SQLite_Example
{
    internal class DatabaseHelper
    {
        private static string connectionString = "Data Source=people.db;Version=3;";

        // Create table if not exists
        public static void InitializeDatabase()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Person (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Name TEXT NOT NULL,
                                Age INTEGER NOT NULL)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
        }

        // Insert a new person
        public static void InsertPerson(Person person)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Person (Name, Age) VALUES (@Name, @Age)";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", person.Name);
                cmd.Parameters.AddWithValue("@Age", person.Age);
                cmd.ExecuteNonQuery();
            }
        }

        // Get all persons from the table
        public static List<Person> GetAllPersons()
        {
            List<Person> list = new List<Person>();

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Person";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Person p = new Person();
                    p.Id = Convert.ToInt32(reader["Id"]);
                    p.Name = reader["Name"].ToString();
                    p.Age = Convert.ToInt32(reader["Age"]);
                    list.Add(p);
                }
            }

            return list;
        }
    }
}