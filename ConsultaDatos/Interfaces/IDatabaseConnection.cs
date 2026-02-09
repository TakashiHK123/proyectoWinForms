using System.Data;

namespace ConsultaDatos.Interfaces
{
    public interface IDatabaseConnection
    {
        IDbConnection GetConnection();
        void InitializeDatabase();
    }
}
