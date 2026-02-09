using System.Data;

namespace ConsultaDatos.API.Interfaces
{
    public interface IDatabaseConnection
    {
        IDbConnection GetConnection();
        void InitializeDatabase();
    }
}
