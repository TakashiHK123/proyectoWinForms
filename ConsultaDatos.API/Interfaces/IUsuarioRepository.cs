using ConsultaDatos.API.Models;

namespace ConsultaDatos.API.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario? ObtenerPorUsername(string username);
        Usuario? ObtenerPorId(int id);
        Usuario Crear(Usuario usuario);
    }
}
