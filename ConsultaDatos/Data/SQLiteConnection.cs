using System;
using System.Data;
using System.Data.SQLite;
using ConsultaDatos.Interfaces;

namespace ConsultaDatos.Data
{
    public class SQLiteConnection : IDatabaseConnection
    {
        private readonly string _connectionString;

        public SQLiteConnection(string databasePath = "personas.db")
        {
            _connectionString = $"Data Source={databasePath};Version=3;";
        }

        public IDbConnection GetConnection()
        {
            return new System.Data.SQLite.SQLiteConnection(_connectionString);
        }

        public void InitializeDatabase()
        {
            using var connection = GetConnection();
            connection.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Personas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CI TEXT NOT NULL UNIQUE,
                    Nombre TEXT NOT NULL,
                    Apellido TEXT NOT NULL,
                    Email TEXT,
                    Telefono TEXT,
                    Direccion TEXT
                );";

            using var command = connection.CreateCommand();
            command.CommandText = createTableQuery;
            command.ExecuteNonQuery();

            InsertSampleData(connection);
        }

        private void InsertSampleData(IDbConnection connection)
        {
            string checkQuery = "SELECT COUNT(*) FROM Personas";
            using var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = checkQuery;
            var count = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (count == 0)
            {
                string insertQuery = @"
                    INSERT INTO Personas (CI, Nombre, Apellido, Email, Telefono, Direccion) VALUES
                    ('12345678', 'Juan', 'Pérez', 'juan.perez@email.com', '099123456', 'Av. Principal 123'),
                    ('87654321', 'María', 'González', 'maria.gonzalez@email.com', '099654321', 'Calle Secundaria 456'),
                    ('11223344', 'Carlos', 'Rodríguez', 'carlos.rodriguez@email.com', '099112233', 'Bulevar Central 789');";

                using var insertCommand = connection.CreateCommand();
                insertCommand.CommandText = insertQuery;
                insertCommand.ExecuteNonQuery();
            }
        }
    }
}
