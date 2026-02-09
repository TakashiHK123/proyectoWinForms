using System;
using System.Data;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDatabaseConnection _databaseConnection;

        public UsuarioRepository(IDatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public Usuario? ObtenerPorUsername(string username)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = "SELECT Id, Username, PasswordHash, Rol, FechaCreacion FROM Usuarios WHERE Username = @Username";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@Username";
            parameter.Value = username;
            command.Parameters.Add(parameter);

            using var reader = command.ExecuteReader();
            
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Rol = reader.GetString(3),
                    FechaCreacion = DateTime.Parse(reader.GetString(4))
                };
            }

            return null;
        }

        public Usuario? ObtenerPorId(int id)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = "SELECT Id, Username, PasswordHash, Rol, FechaCreacion FROM Usuarios WHERE Id = @Id";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@Id";
            parameter.Value = id;
            command.Parameters.Add(parameter);

            using var reader = command.ExecuteReader();
            
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Rol = reader.GetString(3),
                    FechaCreacion = DateTime.Parse(reader.GetString(4))
                };
            }

            return null;
        }

        public Usuario Crear(Usuario usuario)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"INSERT INTO Usuarios (Username, PasswordHash, Rol, FechaCreacion) 
                           VALUES (@Username, @PasswordHash, @Rol, @FechaCreacion);
                           SELECT last_insert_rowid();";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@Username", usuario.Username);
            AddParameter(command, "@PasswordHash", usuario.PasswordHash);
            AddParameter(command, "@Rol", usuario.Rol);
            AddParameter(command, "@FechaCreacion", usuario.FechaCreacion.ToString("yyyy-MM-dd HH:mm:ss"));

            usuario.Id = Convert.ToInt32(command.ExecuteScalar());
            return usuario;
        }

        private void AddParameter(IDbCommand command, string name, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}
