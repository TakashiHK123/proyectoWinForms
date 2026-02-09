using ConsultaDatos.Models;

namespace ConsultaDatos.Interfaces
{
    public interface IPersonaService
    {
        Persona? ConsultarPorCI(string ci);
    }
}
