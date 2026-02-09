using System;
using ConsultaDatos.Interfaces;
using ConsultaDatos.Models;

namespace ConsultaDatos.Services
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
            {
                throw new ArgumentException("El CI no puede estar vacío", nameof(ci));
            }

            return _personaRepository.ObtenerPorCI(ci.Trim());
        }
    }
}
