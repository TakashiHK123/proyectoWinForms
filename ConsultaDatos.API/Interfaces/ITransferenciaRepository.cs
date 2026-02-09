using System.Collections.Generic;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Interfaces
{
    public interface ITransferenciaRepository
    {
        Transferencia Crear(Transferencia transferencia);
        Transferencia? ObtenerPorId(int id);
        IEnumerable<Transferencia> ObtenerPorPersona(string ci);
    }
}
