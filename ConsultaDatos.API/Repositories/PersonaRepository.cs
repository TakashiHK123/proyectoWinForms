using System;
using System.Collections.Generic;
using System.Data;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly IDatabaseConnection _databaseConnection;

        public PersonaRepository(IDatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public Persona? ObtenerPorCI(string ci)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = "SELECT Id, CI, Nombre, Apellido, Email, Telefono, Direccion FROM Personas WHERE CI = @CI";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@CI";
            parameter.Value = ci;
            command.Parameters.Add(parameter);

            using var reader = command.ExecuteReader();
            
            if (reader.Read())
            {
                return new Persona
                {
                    Id = reader.GetInt32(0),
                    CI = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Apellido = reader.GetString(3),
                    Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    Telefono = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Direccion = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                };
            }

            return null;
        }

        public Persona Crear(Persona persona)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"INSERT INTO Personas (CI, Nombre, Apellido, Email, Telefono, Direccion) 
                           VALUES (@CI, @Nombre, @Apellido, @Email, @Telefono, @Direccion);
                           SELECT last_insert_rowid();";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@CI", persona.CI);
            AddParameter(command, "@Nombre", persona.Nombre);
            AddParameter(command, "@Apellido", persona.Apellido);
            AddParameter(command, "@Email", persona.Email);
            AddParameter(command, "@Telefono", persona.Telefono);
            AddParameter(command, "@Direccion", persona.Direccion);

            persona.Id = Convert.ToInt32(command.ExecuteScalar());
            return persona;
        }

        public Persona? Actualizar(Persona persona)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"UPDATE Personas 
                           SET Nombre = @Nombre, Apellido = @Apellido, Email = @Email, 
                               Telefono = @Telefono, Direccion = @Direccion 
                           WHERE CI = @CI";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@CI", persona.CI);
            AddParameter(command, "@Nombre", persona.Nombre);
            AddParameter(command, "@Apellido", persona.Apellido);
            AddParameter(command, "@Email", persona.Email);
            AddParameter(command, "@Telefono", persona.Telefono);
            AddParameter(command, "@Direccion", persona.Direccion);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0 ? persona : null;
        }

        public IEnumerable<Persona> ObtenerTodas()
        {
            var personas = new List<Persona>();
            
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = "SELECT Id, CI, Nombre, Apellido, Email, Telefono, Direccion FROM Personas";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                personas.Add(new Persona
                {
                    Id = reader.GetInt32(0),
                    CI = reader.GetString(1),
                    Nombre = reader.GetString(2),
                    Apellido = reader.GetString(3),
                    Email = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    Telefono = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Direccion = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                });
            }

            return personas;
        }

        private void AddParameter(System.Data.IDbCommand command, string name, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}
