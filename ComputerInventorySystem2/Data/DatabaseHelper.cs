using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using ComputerInventorySystem2.Models;

namespace ComputerInventorySystem2.Data
{
    public class DatabaseHelper
    {
        private string _databasePath;
        private string _connectionString;

        public DatabaseHelper()
        {
            // Путь к базе данных в папке приложения
            _databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "computers.db");
            _connectionString = $"Data Source={_databasePath};Version=3;";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();

                    string createTableQuery = @"
                        CREATE TABLE IF NOT EXISTS Computers (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            InventoryNumber TEXT NOT NULL,
                            Model TEXT,
                            Processor TEXT,
                            RAM TEXT,
                            Storage TEXT,
                            Status TEXT,
                            Department TEXT,
                            Location TEXT,
                            Notes TEXT
                        )";

                    using (var command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                throw;
            }
        }

        public List<Computer> GetComputers()
        {
            var computers = new List<Computer>();

            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Computers";

                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            computers.Add(new Computer
                            {
                                Id = reader.GetInt32(0),
                                InventoryNumber = reader.GetString(1),
                                Model = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Processor = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                RAM = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Storage = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Status = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                Department = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                Location = reader.IsDBNull(8) ? "" : reader.GetString(8),
                                Notes = reader.IsDBNull(9) ? "" : reader.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetComputers error: {ex.Message}");
            }

            return computers;
        }

        public void AddComputer(Computer computer)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Computers 
                                    (InventoryNumber, Model, Processor, RAM, Storage, Status, Department, Location, Notes)
                                    VALUES (@invNum, @model, @processor, @ram, @storage, @status, @department, @location, @notes)";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@invNum", computer.InventoryNumber ?? "");
                        command.Parameters.AddWithValue("@model", computer.Model ?? "");
                        command.Parameters.AddWithValue("@processor", computer.Processor ?? "");
                        command.Parameters.AddWithValue("@ram", computer.RAM ?? "");
                        command.Parameters.AddWithValue("@storage", computer.Storage ?? "");
                        command.Parameters.AddWithValue("@status", computer.Status ?? "");
                        command.Parameters.AddWithValue("@department", computer.Department ?? "");
                        command.Parameters.AddWithValue("@location", computer.Location ?? "");
                        command.Parameters.AddWithValue("@notes", computer.Notes ?? "");

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AddComputer error: {ex.Message}");
                throw;
            }
        }

        public void UpdateComputer(Computer computer)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Computers SET 
                                    InventoryNumber = @invNum,
                                    Model = @model,
                                    Processor = @processor,
                                    RAM = @ram,
                                    Storage = @storage,
                                    Status = @status,
                                    Department = @department,
                                    Location = @location,
                                    Notes = @notes
                                    WHERE Id = @id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", computer.Id);
                        command.Parameters.AddWithValue("@invNum", computer.InventoryNumber ?? "");
                        command.Parameters.AddWithValue("@model", computer.Model ?? "");
                        command.Parameters.AddWithValue("@processor", computer.Processor ?? "");
                        command.Parameters.AddWithValue("@ram", computer.RAM ?? "");
                        command.Parameters.AddWithValue("@storage", computer.Storage ?? "");
                        command.Parameters.AddWithValue("@status", computer.Status ?? "");
                        command.Parameters.AddWithValue("@department", computer.Department ?? "");
                        command.Parameters.AddWithValue("@location", computer.Location ?? "");
                        command.Parameters.AddWithValue("@notes", computer.Notes ?? "");

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateComputer error: {ex.Message}");
                throw;
            }
        }

        public void DeleteComputer(int id)
        {
            try
            {
                using (var connection = new SQLiteConnection(_connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Computers WHERE Id = @id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteComputer error: {ex.Message}");
                throw;
            }
        }
    }
}