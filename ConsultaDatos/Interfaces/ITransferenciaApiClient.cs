using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultaDatos.Models;

namespace ConsultaDatos.Interfaces
{
    public interface ITransferenciaApiClient
    {
        Task<Transferencia> RealizarTransferenciaAsync(TransferenciaDto transferenciaDto);
        Task<IEnumerable<Transferencia>> ObtenerPorPersonaAsync(string ci);
    }
}
