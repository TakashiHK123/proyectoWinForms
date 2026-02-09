using System.Collections.Generic;
using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Interfaces
{
    public interface ITransferenciaService
    {
        Transferencia RealizarTransferencia(TransferenciaDto transferenciaDto);
        Transferencia? ObtenerPorId(int id);
        IEnumerable<Transferencia> ObtenerPorPersona(string ci);
    }
}
