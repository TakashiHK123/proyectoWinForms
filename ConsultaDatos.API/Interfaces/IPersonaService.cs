using System.Collections.Generic;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Interfaces
{
    public interface IPersonaService
    {
        Persona? ConsultarPorCI(string ci);
        Persona CrearPersona(PersonaDto personaDto);
        Persona? ActualizarPersona(string ci, PersonaDto personaDto);
        IEnumerable<Persona> ObtenerTodas();
    }
}
