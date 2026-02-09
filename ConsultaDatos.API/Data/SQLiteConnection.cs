using System;
using System.Data;
using System.Data.SQLite;
using ConsultaDatos.API.Interfaces;

namespace ConsultaDatos.API.Data
{
    public class SQLiteConnection : IDatabaseConnection
    {
        private readonly string _connectionString;

        public SQLiteConnection(string databasePath = "personas_api.db")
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

            string createPersonasTable = @"
                CREATE TABLE IF NOT EXISTS Personas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CI TEXT NOT NULL UNIQUE,
                    Nombre TEXT NOT NULL,
                    Apellido TEXT NOT NULL,
                    Email TEXT,
                    Telefono TEXT,
                    Direccion TEXT
                );";

            string createTransferenciasTable = @"
                CREATE TABLE IF NOT EXISTS Transferencias (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CIOrigen TEXT NOT NULL,
                    CIDestino TEXT NOT NULL,
                    Monto REAL NOT NULL,
                    Fecha TEXT NOT NULL,
                    Concepto TEXT,
                    Estado TEXT NOT NULL,
                    FOREIGN KEY (CIOrigen) REFERENCES Personas(CI),
                    FOREIGN KEY (CIDestino) REFERENCES Personas(CI)
                );";

            string createUsuariosTable = @"
                CREATE TABLE IF NOT EXISTS Usuarios (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Rol TEXT NOT NULL,
                    FechaCreacion TEXT NOT NULL
                );";

            using var command = connection.CreateCommand();
            command.CommandText = createPersonasTable;
            command.ExecuteNonQuery();

            command.CommandText = createTransferenciasTable;
            command.ExecuteNonQuery();

            command.CommandText = createUsuariosTable;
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

            // Insertar usuarios de prueba (password: "admin123" y "user123")
            string checkUsuariosQuery = "SELECT COUNT(*) FROM Usuarios";
            using var checkUsuariosCommand = connection.CreateCommand();
            checkUsuariosCommand.CommandText = checkUsuariosQuery;
            var usuariosCount = Convert.ToInt32(checkUsuariosCommand.ExecuteScalar());

            if (usuariosCount == 0)
            {
                // Hash de "admin123" y "user123"
                string insertUsuariosQuery = @"
                    INSERT INTO Usuarios (Username, PasswordHash, Rol, FechaCreacion) VALUES
                    ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', datetime('now')),
                    ('usuario', 'BPiZbadjt6lpsQKO4wB1aerzpjVIbdqyEdUSyFud+Ps=', 'Usuario', datetime('now'));";

                using var insertUsuariosCommand = connection.CreateCommand();
                insertUsuariosCommand.CommandText = insertUsuariosQuery;
                insertUsuariosCommand.ExecuteNonQuery();
            }
        }
    }
}
