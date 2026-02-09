using System;
using System.Data;
using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;

namespace ConsultaDatos.Repositories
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
    }
}
