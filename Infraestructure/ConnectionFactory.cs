using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Infraestructure;

public interface IConnectionFactory
{
    IDbConnection CreateConnection();
}

public class SqlConnectionFactory : IConnectionFactory
{
    private readonly string masterConnection;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        masterConnection = configuration.GetConnectionString("NDialConnection")
            ?? throw new InvalidOperationException("El string de conexion 'MasterDatabase' no se encuentra configurado en el appsettings.json");
    }

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(masterConnection);
    }

}


