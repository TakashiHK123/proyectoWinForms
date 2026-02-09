using System;
using System.Collections.Generic;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Services
{
    public class TransferenciaService : ITransferenciaService
    {
        private readonly ITransferenciaRepository _transferenciaRepository;
        private readonly IPersonaRepository _personaRepository;

        public TransferenciaService(
            ITransferenciaRepository transferenciaRepository,
            IPersonaRepository personaRepository)
        {
            _transferenciaRepository = transferenciaRepository;
            _personaRepository = personaRepository;
        }

        public Transferencia RealizarTransferencia(TransferenciaDto transferenciaDto)
        {
            ValidarTransferencia(transferenciaDto);

            var transferencia = new Transferencia
            {
                CIOrigen = transferenciaDto.CIOrigen.Trim(),
                CIDestino = transferenciaDto.CIDestino.Trim(),
                Monto = transferenciaDto.Monto,
                Fecha = DateTime.Now,
                Concepto = transferenciaDto.Concepto?.Trim() ?? string.Empty,
                Estado = "Completada"
            };

            return _transferenciaRepository.Crear(transferencia);
        }

        public Transferencia? ObtenerPorId(int id)
        {
            return _transferenciaRepository.ObtenerPorId(id);
        }

        public IEnumerable<Transferencia> ObtenerPorPersona(string ci)
        {
            if (string.IsNullOrWhiteSpace(ci))
                throw new ArgumentException("El CI no puede estar vacío");

            return _transferenciaRepository.ObtenerPorPersona(ci.Trim());
        }

        private void ValidarTransferencia(TransferenciaDto transferenciaDto)
        {
            if (string.IsNullOrWhiteSpace(transferenciaDto.CIOrigen))
                throw new ArgumentException("El CI de origen es requerido");

            if (string.IsNullOrWhiteSpace(transferenciaDto.CIDestino))
                throw new ArgumentException("El CI de destino es requerido");

            if (transferenciaDto.CIOrigen == transferenciaDto.CIDestino)
                throw new InvalidOperationException("No se puede transferir a la misma persona");

            if (transferenciaDto.Monto <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero");

            var personaOrigen = _personaRepository.ObtenerPorCI(transferenciaDto.CIOrigen);
            if (personaOrigen == null)
                throw new InvalidOperationException("La persona de origen no existe");

            var personaDestino = _personaRepository.ObtenerPorCI(transferenciaDto.CIDestino);
            if (personaDestino == null)
                throw new InvalidOperationException("La persona de destino no existe");
        }

        IEnumerable<Transferencia> ITransferenciaService.ObtenerPorPersona(string ci)
        {
            throw new NotImplementedException();
        }
    }
}
