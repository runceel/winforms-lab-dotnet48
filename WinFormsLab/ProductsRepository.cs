using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace WinFormsLab
{
    internal sealed class ProductsRepository
    {
        private readonly string databasePath;
        private readonly string connectionString;

        public ProductsRepository(string databasePath)
        {
            this.databasePath = databasePath;
            connectionString = new SQLiteConnectionStringBuilder { DataSource = databasePath }.ConnectionString;
        }

        public void Initialize()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(databasePath));
            using (var connection = OpenConnection())
            using (var command = new SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS Products (Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "Name TEXT NOT NULL, Quantity INTEGER NOT NULL DEFAULT 0 " +
                "CHECK (Quantity BETWEEN 0 AND 2147483647))", connection))
            {
                command.ExecuteNonQuery();
            }
        }

        public void Fill(DataTable products)
        {
            using (var connection = OpenConnection())
            using (var adapter = new SQLiteDataAdapter(
                "SELECT Id, Name, Quantity FROM Products ORDER BY Name, Id", connection))
            {
                var refreshed = products.Clone();
                adapter.Fill(refreshed);
                products.Clear();
                products.Merge(refreshed);
            }
        }

        public void Insert(string name)
        {
            using (var connection = OpenConnection())
            using (var command = new SQLiteCommand("INSERT INTO Products (Name, Quantity) VALUES (@name, 0)", connection))
            {
                command.Parameters.Add("@name", DbType.String).Value = name;
                command.ExecuteNonQuery();
            }
        }

        public bool UpdateName(long id, string name)
        {
            using (var connection = OpenConnection())
            using (var command = new SQLiteCommand("UPDATE Products SET Name = @name WHERE Id = @id", connection))
            {
                command.Parameters.Add("@name", DbType.String).Value = name;
                command.Parameters.Add("@id", DbType.Int64).Value = id;
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool Delete(long id)
        {
            using (var connection = OpenConnection())
            using (var command = new SQLiteCommand("DELETE FROM Products WHERE Id = @id", connection))
            {
                command.Parameters.Add("@id", DbType.Int64).Value = id;
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool AdjustQuantity(long id, int adjustment)
        {
            using (var connection = OpenConnection())
            using (var command = new SQLiteCommand(
                "UPDATE Products SET Quantity = Quantity + @adjustment " +
                "WHERE Id = @id AND Quantity + @adjustment BETWEEN 0 AND 2147483647", connection))
            {
                command.Parameters.Add("@adjustment", DbType.Int32).Value = adjustment;
                command.Parameters.Add("@id", DbType.Int64).Value = id;
                return command.ExecuteNonQuery() == 1;
            }
        }

        private SQLiteConnection OpenConnection()
        {
            var connection = new SQLiteConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
