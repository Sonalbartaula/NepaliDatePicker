using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace BSDateLibrary
{
    /// <summary>
    /// Handles database operations for holiday storage
    /// </summary>
    public static class DatabaseHelper
    {
        private static string dbFileName = "holidays.db";
        private static string connectionString = $"Data Source={dbFileName};Version=3;";

        /// <summary>
        /// Initialize database and create table if it doesn't exist
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                // Create database file if it doesn't exist
                if (!File.Exists(dbFileName))
                {
                    SQLiteConnection.CreateFile(dbFileName);
                }

                // Create table if it doesn't exist
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS CompanyHolidays (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FiscalYear TEXT NOT NULL,
                            HolidayName TEXT NOT NULL,
                            StartDateBS TEXT NOT NULL,
                            EndDateBS TEXT NOT NULL,
                            StartDateAD TEXT NOT NULL,
                            EndDateAD TEXT NOT NULL,
                            CreatedDate TEXT DEFAULT CURRENT_TIMESTAMP
                        )";

                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error initializing database: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get SQLite connection
        /// </summary>
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        /// <summary>
        /// Execute non-query command (INSERT, UPDATE, DELETE)
        /// </summary>
        public static int ExecuteNonQuery(string query, params SQLiteParameter[] parameters)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing query: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Execute query and return DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string query, params SQLiteParameter[] parameters)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing query: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Execute scalar query (returns single value)
        /// </summary>
        public static object ExecuteScalar(string query, params SQLiteParameter[] parameters)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        return command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing scalar query: {ex.Message}", ex);
            }
        }
    }
}