using System.Data;
using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;

namespace AcdSupportManager.DataAccess.Repositories;

public class DeployFileRepository : BaseRepository, IDeployFileRepository
{
    public DeployFileRepository(SqlConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IEnumerable<DeployFile>> GetAllAsync()
    {
        const string query = @"
            SELECT df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
                   df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
                   p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
            FROM DeployFiles df
            LEFT JOIN Projects p ON df.ProjectId = p.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.IsDeleted = 0
            ORDER BY df.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var files = new List<DeployFile>();
        while (await reader.ReadAsync())
        {
            files.Add(MapReaderToDeployFile(reader));
        }
        
        return files;
    }

    public async Task<IEnumerable<DeployFile>> GetByProjectIdAsync(int projectId)
    {
        const string query = @"
            SELECT df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
                   df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
                   p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
            FROM DeployFiles df
            LEFT JOIN Projects p ON df.ProjectId = p.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.ProjectId = @ProjectId AND df.IsDeleted = 0
            ORDER BY df.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@ProjectId", projectId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var files = new List<DeployFile>();
        while (await reader.ReadAsync())
        {
            files.Add(MapReaderToDeployFile(reader));
        }
        
        return files;
    }

    public async Task<IEnumerable<DeployFile>> GetByUserIdAsync(int userId)
    {
        const string query = @"SELECT df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
       df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
       p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
FROM DeployFiles df
LEFT JOIN Projects p ON df.ProjectId = p.Id
LEFT JOIN Users u ON df.UploadedByUserId = u.Id
WHERE df.UploadedByUserId = @UserId AND p.IsActive = 1 AND df.IsDeleted = 0
ORDER BY df.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@UserId", userId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var files = new List<DeployFile>();
        while (await reader.ReadAsync())
        {
            files.Add(MapReaderToDeployFile(reader));
        }
        
        return files;
    }

    public async Task<DeployFile?> GetByIdAsync(int id)
    {
        const string query = @"
            SELECT df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
                   df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
                   p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
            FROM DeployFiles df
            LEFT JOIN Projects p ON df.ProjectId = p.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.Id = @Id AND df.IsDeleted = 0";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapReaderToDeployFile(reader);
        }
        
        return null;
    }

    public async Task<DeployFile?> GetLatestByProjectIdAsync(int projectId)
    {
        const string query = @"
            SELECT TOP 1 df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
                   df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
                   p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
            FROM DeployFiles df
            LEFT JOIN Projects p ON df.ProjectId = p.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.ProjectId = @ProjectId AND df.IsDeleted = 0
            ORDER BY df.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@ProjectId", projectId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapReaderToDeployFile(reader);
        }
        
        return null;
    }

    public async Task<IEnumerable<DeployFile>> GetRecentFilesAsync(int count = 10)
    {
        const string query = @"
            SELECT TOP (@Count) df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
                   df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
                   p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
            FROM DeployFiles df
            LEFT JOIN Projects p ON df.ProjectId = p.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.IsDeleted = 0
            ORDER BY df.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Count", count);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var files = new List<DeployFile>();
        while (await reader.ReadAsync())
        {
            files.Add(MapReaderToDeployFile(reader));
        }
        
        return files;
    }

    public async Task<IEnumerable<DeployFile>> GetAllWithDetailsAsync()
    {
        const string query = @"
           SELECT df.Id, df.Version, df.Notes, df.FilePath, df.OriginalFileName, 
       df.FileSizeInBytes, df.UploadedAt, df.ProjectId, df.UploadedByUserId,
       p.Name as ProjectName, u.UserName as UploadedByUserName, u.FullName as UploadedByFullName
FROM DeployFiles df
LEFT JOIN Projects p ON df.ProjectId = p.Id
LEFT JOIN Users u ON df.UploadedByUserId = u.Id
WHERE p.IsActive = 1 AND df.IsDeleted = 0
ORDER BY df.UploadedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var files = new List<DeployFile>();
        while (await reader.ReadAsync())
        {
            files.Add(MapReaderToDeployFile(reader));
        }
        
        return files;
    }

    public async Task<int> CreateAsync(DeployFile deployFile)
    {
        const string query = @"
            INSERT INTO DeployFiles (Version, Notes, FilePath, OriginalFileName, FileSizeInBytes, 
                                   UploadedAt, ProjectId, UploadedByUserId)
            VALUES (@Version, @Notes, @FilePath, @OriginalFileName, @FileSizeInBytes, 
                    @UploadedAt, @ProjectId, @UploadedByUserId);
            SELECT SCOPE_IDENTITY();";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        command.Parameters.AddWithValue("@Version", deployFile.Version);
        command.Parameters.AddWithValue("@Notes", (object?)deployFile.Notes ?? DBNull.Value);
        command.Parameters.AddWithValue("@FilePath", deployFile.FilePath);
        command.Parameters.AddWithValue("@OriginalFileName", deployFile.OriginalFileName);
        command.Parameters.AddWithValue("@FileSizeInBytes", deployFile.FileSizeInBytes);
        command.Parameters.AddWithValue("@UploadedAt", deployFile.UploadedAt);
        command.Parameters.AddWithValue("@ProjectId", deployFile.ProjectId);
        command.Parameters.AddWithValue("@UploadedByUserId", deployFile.UploadedByUserId);
        
        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(DeployFile deployFile)
    {
        const string query = @"
            UPDATE DeployFiles 
            SET Version = @Version, Notes = @Notes
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        command.Parameters.AddWithValue("@Id", deployFile.Id);
        command.Parameters.AddWithValue("@Version", deployFile.Version);
        command.Parameters.AddWithValue("@Notes", (object?)deployFile.Notes ?? DBNull.Value);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string query = "UPDATE DeployFiles SET IsDeleted = 1 WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> FileExistsAsync(string filePath)
    {
        const string query = "SELECT COUNT(1) FROM DeployFiles WHERE FilePath = @FilePath";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@FilePath", filePath);
        
        await connection.OpenAsync();
        var count = (int)await command.ExecuteScalarAsync();
        return count > 0;
    }

    public async Task<int> GetFileCountByProjectIdAsync(int projectId)
    {
        const string query = "SELECT COUNT(*) FROM DeployFiles WHERE ProjectId = @ProjectId";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@ProjectId", projectId);
        
        await connection.OpenAsync();
        return (int)await command.ExecuteScalarAsync();
    }

    public async Task<long> GetTotalFileSizeByProjectIdAsync(int projectId)
    {
        const string query = "SELECT ISNULL(SUM(FileSizeInBytes), 0) FROM DeployFiles WHERE ProjectId = @ProjectId";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@ProjectId", projectId);
        
        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }

    private static DeployFile MapReaderToDeployFile(SqlDataReader reader)
    {
        var deployFile = new DeployFile
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Version = reader.GetString(reader.GetOrdinal("Version")),
            Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
            FilePath = reader.GetString(reader.GetOrdinal("FilePath")),
            OriginalFileName = reader.GetString(reader.GetOrdinal("OriginalFileName")),
            FileSizeInBytes = reader.GetInt64(reader.GetOrdinal("FileSizeInBytes")),
            UploadedAt = reader.GetDateTime(reader.GetOrdinal("UploadedAt")),
            ProjectId = reader.GetInt32(reader.GetOrdinal("ProjectId")),
            UploadedByUserId = reader.GetInt32(reader.GetOrdinal("UploadedByUserId"))
        };

        // Add project information if available
        if (!reader.IsDBNull(reader.GetOrdinal("ProjectName")))
        {
            deployFile.Project = new Project
            {
                Id = deployFile.ProjectId,
                Name = reader.GetString(reader.GetOrdinal("ProjectName"))
            };
        }

        // Add user information if available
        if (!reader.IsDBNull(reader.GetOrdinal("UploadedByUserName")))
        {
            deployFile.UploadedByUser = new User
            {
                Id = deployFile.UploadedByUserId,
                UserName = reader.GetString(reader.GetOrdinal("UploadedByUserName")),
                FullName = reader.IsDBNull(reader.GetOrdinal("UploadedByFullName")) 
                    ? string.Empty 
                    : reader.GetString(reader.GetOrdinal("UploadedByFullName"))
            };
        }

        return deployFile;
    }
} 