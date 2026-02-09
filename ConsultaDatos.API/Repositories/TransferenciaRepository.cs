using System;
using System.Collections.Generic;
using System.Data;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Repositories
{
    public class TransferenciaRepository : ITransferenciaRepository
    {
        private readonly IDatabaseConnection _databaseConnection;

        public TransferenciaRepository(IDatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public Transferencia Crear(Transferencia transferencia)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"INSERT INTO Transferencias (CIOrigen, CIDestino, Monto, Fecha, Concepto, Estado) 
                           VALUES (@CIOrigen, @CIDestino, @Monto, @Fecha, @Concepto, @Estado);
                           SELECT last_insert_rowid();";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            AddParameter(command, "@CIOrigen", transferencia.CIOrigen);
            AddParameter(command, "@CIDestino", transferencia.CIDestino);
            AddParameter(command, "@Monto", transferencia.Monto);
            AddParameter(command, "@Fecha", transferencia.Fecha.ToString("yyyy-MM-dd HH:mm:ss"));
            AddParameter(command, "@Concepto", transferencia.Concepto);
            AddParameter(command, "@Estado", transferencia.Estado);

            transferencia.Id = Convert.ToInt32(command.ExecuteScalar());
            return transferencia;
        }

        public Transferencia? ObtenerPorId(int id)
        {
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = "SELECT Id, CIOrigen, CIDestino, Monto, Fecha, Concepto, Estado FROM Transferencias WHERE Id = @Id";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@Id";
            parameter.Value = id;
            command.Parameters.Add(parameter);

            using var reader = command.ExecuteReader();
            
            if (reader.Read())
            {
                return new Transferencia
                {
                    Id = reader.GetInt32(0),
                    CIOrigen = reader.GetString(1),
                    CIDestino = reader.GetString(2),
                    Monto = reader.GetDecimal(3),
                    Fecha = DateTime.Parse(reader.GetString(4)),
                    Concepto = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Estado = reader.GetString(6)
                };
            }

            return null;
        }

        public IEnumerable<Transferencia> ObtenerPorPersona(string ci)
        {
            var transferencias = new List<Transferencia>();
            
            using var connection = _databaseConnection.GetConnection();
            connection.Open();

            string query = @"SELECT Id, CIOrigen, CIDestino, Monto, Fecha, Concepto, Estado 
                           FROM Transferencias 
                           WHERE CIOrigen = @CI OR CIDestino = @CI
                           ORDER BY Fecha DESC";
            
            using var command = connection.CreateCommand();
            command.CommandText = query;
            
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@CI";
            parameter.Value = ci;
            command.Parameters.Add(parameter);

            using var reader = command.ExecuteReader();
            
            while (reader.Read())
            {
                transferencias.Add(new Transferencia
                {
                    Id = reader.GetInt32(0),
                    CIOrigen = reader.GetString(1),
                    CIDestino = reader.GetString(2),
                    Monto = reader.GetDecimal(3),
                    Fecha = DateTime.Parse(reader.GetString(4)),
                    Concepto = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                    Estado = reader.GetString(6)
                });
            }

            return transferencias;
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
