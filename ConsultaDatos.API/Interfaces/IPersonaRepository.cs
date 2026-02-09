using System.Collections.Generic;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Interfaces
{
    public interface IPersonaRepository
    {
        Persona? ObtenerPorCI(string ci);
        Persona Crear(Persona persona);
        Persona? Actualizar(Persona persona);
        IEnumerable<Persona> ObtenerTodas();
    }
}
