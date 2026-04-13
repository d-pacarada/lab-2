using Microsoft.Data.SqlClient;

namespace MyApp.Api.Data;

public class SqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("SqlServer")!;
    }

    public SqlConnection Create() => new SqlConnection(_connectionString);
}