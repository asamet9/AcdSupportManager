using Microsoft.Data.SqlClient;
using AcdSupportManager.DataAccess.ConnectionFactory;

namespace AcdSupportManager.DataAccess.Repositories;

public abstract class BaseRepository
{
    protected readonly SqlConnectionFactory _connectionFactory;

    protected BaseRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    protected async Task<T?> ExecuteScalarAsync<T>(string sql, params SqlParameter[] parameters)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(sql, connection);
        
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        var result = await command.ExecuteScalarAsync();
        return result == null || result == DBNull.Value ? default(T) : (T)result;
    }

    protected async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(sql, connection);
        
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        return await command.ExecuteNonQueryAsync();
    }

    protected async Task<List<T>> ExecuteReaderAsync<T>(string sql, Func<SqlDataReader, T> mapper, params SqlParameter[] parameters)
    {
        var results = new List<T>();

        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(sql, connection);
        
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(mapper(reader));
        }

        return results;
    }

    protected async Task<T?> ExecuteReaderSingleAsync<T>(string sql, Func<SqlDataReader, T> mapper, params SqlParameter[] parameters) where T : class
    {
        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand(sql, connection);
        
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return mapper(reader);
        }

        return null;
    }
} 