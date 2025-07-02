using System.Data;
using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;

namespace AcdSupportManager.DataAccess.Repositories;

public class ProjectRepository : BaseRepository, IProjectRepository
{
    public ProjectRepository(SqlConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        const string query = @"
            SELECT p.Id, p.Name, p.Description, p.CreatedAt, p.CreatedByUserId, p.IsActive,
                   u.UserName as CreatedByUserName, u.FullName as CreatedByFullName
            FROM Projects p
            LEFT JOIN Users u ON p.CreatedByUserId = u.Id
            ORDER BY p.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var projects = new List<Project>();
        while (await reader.ReadAsync())
        {
            projects.Add(MapReaderToProject(reader));
        }
        
        return projects;
    }

    public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
    {
        const string query = @"
            SELECT p.Id, p.Name, p.Description, p.CreatedAt, p.CreatedByUserId, p.IsActive,
                   u.UserName as CreatedByUserName, u.FullName as CreatedByFullName
            FROM Projects p
            LEFT JOIN Users u ON p.CreatedByUserId = u.Id
            WHERE p.IsActive = 1
            ORDER BY p.Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var projects = new List<Project>();
        while (await reader.ReadAsync())
        {
            projects.Add(MapReaderToProject(reader));
        }
        
        return projects;
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        const string query = @"
            SELECT p.Id, p.Name, p.Description, p.CreatedAt, p.CreatedByUserId, p.IsActive,
                   u.UserName as CreatedByUserName, u.FullName as CreatedByFullName
            FROM Projects p
            LEFT JOIN Users u ON p.CreatedByUserId = u.Id
            WHERE p.Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapReaderToProject(reader);
        }
        
        return null;
    }

    public async Task<Project?> GetByNameAsync(string name)
    {
        const string query = @"
            SELECT p.Id, p.Name, p.Description, p.CreatedAt, p.CreatedByUserId, p.IsActive,
                   u.UserName as CreatedByUserName, u.FullName as CreatedByFullName
            FROM Projects p
            LEFT JOIN Users u ON p.CreatedByUserId = u.Id
            WHERE p.Name = @Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", name);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapReaderToProject(reader);
        }
        
        return null;
    }

    public async Task<IEnumerable<Project>> GetByUserIdAsync(int userId)
    {
        const string query = @"
            SELECT p.Id, p.Name, p.Description, p.CreatedAt, p.CreatedByUserId, p.IsActive,
                   u.UserName as CreatedByUserName, u.FullName as CreatedByFullName
            FROM Projects p
            LEFT JOIN Users u ON p.CreatedByUserId = u.Id
            WHERE p.CreatedByUserId = @UserId AND p.IsActive = 1
            ORDER BY p.CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@UserId", userId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var projects = new List<Project>();
        while (await reader.ReadAsync())
        {
            projects.Add(MapReaderToProject(reader));
        }
        
        return projects;
    }

    public async Task<int> CreateAsync(Project project)
    {
        const string query = @"
            INSERT INTO Projects (Name, Description, CreatedAt, CreatedByUserId, IsActive)
            VALUES (@Name, @Description, @CreatedAt, @CreatedByUserId, @IsActive);
            SELECT SCOPE_IDENTITY();";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        command.Parameters.AddWithValue("@Name", project.Name);
        command.Parameters.AddWithValue("@Description", (object?)project.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", project.CreatedAt);
        command.Parameters.AddWithValue("@CreatedByUserId", project.CreatedByUserId);
        command.Parameters.AddWithValue("@IsActive", project.IsActive);
        
        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Project project)
    {
        const string query = @"
            UPDATE Projects 
            SET Name = @Name, Description = @Description, IsActive = @IsActive
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        command.Parameters.AddWithValue("@Id", project.Id);
        command.Parameters.AddWithValue("@Name", project.Name);
        command.Parameters.AddWithValue("@Description", (object?)project.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@IsActive", project.IsActive);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string query = "UPDATE Projects SET IsActive = 0 WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> ExistsAsync(string name)
    {
        const string query = "SELECT COUNT(1) FROM Projects WHERE Name = @Name AND IsActive = 1";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", name);
        
        await connection.OpenAsync();
        var count = (int)await command.ExecuteScalarAsync();
        return count > 0;
    }

    private static Project MapReaderToProject(SqlDataReader reader)
    {
        var project = new Project
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            CreatedByUserId = reader.GetInt32(reader.GetOrdinal("CreatedByUserId")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
        };

        // Add user information if available
        if (!reader.IsDBNull(reader.GetOrdinal("CreatedByUserName")))
        {
            project.CreatedByUser = new User
            {
                Id = project.CreatedByUserId,
                UserName = reader.GetString(reader.GetOrdinal("CreatedByUserName")),
                FullName = reader.IsDBNull(reader.GetOrdinal("CreatedByFullName")) 
                    ? string.Empty 
                    : reader.GetString(reader.GetOrdinal("CreatedByFullName"))
            };
        }

        return project;
    }
} 