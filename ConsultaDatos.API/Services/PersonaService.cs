using System;
using ConsultaDatos.API.Interfaces;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly IPersonaRepository _personaRepository;

        public PersonaService(IPersonaRepository personaRepository)
        {
            _personaRepository = personaRepository;
        }

        public Persona? ConsultarPorCI(string ci)
        {
            if (string.IsNullOrWhiteSpace(ci))
                throw new ArgumentException("El CI no puede estar vacío");

            return _personaRepository.ObtenerPorCI(ci.Trim());
        }

        public Persona CrearPersona(PersonaDto personaDto)
        {
            ValidarPersonaDto(personaDto);

            var personaExistente = _personaRepository.ObtenerPorCI(personaDto.CI);
            if (personaExistente != null)
                throw new InvalidOperationException("Ya existe una persona con ese CI");

            var persona = new Persona
            {
                CI = personaDto.CI.Trim(),
                Nombre = personaDto.Nombre.Trim(),
                Apellido = personaDto.Apellido.Trim(),
                Email = personaDto.Email?.Trim() ?? string.Empty,
                Telefono = personaDto.Telefono?.Trim() ?? string.Empty,
                Direccion = personaDto.Direccion?.Trim() ?? string.Empty
            };

            return _personaRepository.Crear(persona);
        }

        public Persona? ActualizarPersona(string ci, PersonaDto personaDto)
        {
            ValidarPersonaDto(personaDto);

            var personaExistente = _personaRepository.ObtenerPorCI(ci);
            if (personaExistente == null)
                return null;

            personaExistente.Nombre = personaDto.Nombre.Trim();
            personaExistente.Apellido = personaDto.Apellido.Trim();
            personaExistente.Email = personaDto.Email?.Trim() ?? string.Empty;
            personaExistente.Telefono = personaDto.Telefono?.Trim() ?? string.Empty;
            personaExistente.Direccion = personaDto.Direccion?.Trim() ?? string.Empty;

            return _personaRepository.Actualizar(personaExistente);
        }

        public System.Collections.Generic.IEnumerable<Persona> ObtenerTodas()
        {
            return _personaRepository.ObtenerTodas();
        }

        private void ValidarPersonaDto(PersonaDto personaDto)
        {
            if (string.IsNullOrWhiteSpace(personaDto.CI))
                throw new ArgumentException("El CI es requerido");

            if (string.IsNullOrWhiteSpace(personaDto.Nombre))
                throw new ArgumentException("El nombre es requerido");

            if (string.IsNullOrWhiteSpace(personaDto.Apellido))
                throw new ArgumentException("El apellido es requerido");
        }
    }
}
