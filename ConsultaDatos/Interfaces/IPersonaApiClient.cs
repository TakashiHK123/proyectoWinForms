using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultaDatos.Models;

namespace ConsultaDatos.Interfaces
{
    public interface IPersonaApiClient
    {
        Task<Persona?> ConsultarPorCIAsync(string ci);
        Task<Persona> CrearPersonaAsync(PersonaDto personaDto);
        Task<IEnumerable<Persona>> ObtenerTodasAsync();
    }
}
