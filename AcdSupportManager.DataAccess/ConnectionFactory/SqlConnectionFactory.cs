using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Configuration;

namespace AcdSupportManager.DataAccess.ConnectionFactory;

public class SqlConnectionFactory
{
    private readonly DatabaseSettings _databaseSettings;

    public SqlConnectionFactory(DatabaseSettings databaseSettings)
    {
        _databaseSettings = databaseSettings;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_databaseSettings.ConnectionString);
    }

    public async Task<SqlConnection> CreateConnectionAsync()
    {
        var connection = new SqlConnection(_databaseSettings.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
} 