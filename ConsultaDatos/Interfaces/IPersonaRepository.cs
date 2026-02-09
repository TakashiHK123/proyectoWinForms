using ConsultaDatos.Models;

namespace ConsultaDatos.Interfaces
{
    public interface IPersonaRepository
    {
        Persona? ObtenerPorCI(string ci);
    }
}
