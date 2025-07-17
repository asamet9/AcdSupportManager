using System.Data;
using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;

namespace AcdSupportManager.DataAccess.Repositories;

public class MenuRepository : BaseRepository, IMenuRepository
{
    public MenuRepository(SqlConnectionFactory connectionFactory) : base(connectionFactory) { }

    public async Task<IEnumerable<Menu>> GetAllAsync()
    {
        const string query = @"
            SELECT Id, Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt, UpdatedAt
            FROM Menus 
            ORDER BY [Order], Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var menus = new List<Menu>();
        while (await reader.ReadAsync())
        {
            menus.Add(MapReaderToMenu(reader));
        }
        
        return menus;
    }

    public async Task<IEnumerable<Menu>> GetByRoleAsync(string role)
    {
        const string query = @"
            SELECT Id, Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt, UpdatedAt
            FROM Menus 
            WHERE IsActive = 1 
            AND (RequiredRole = @Role OR RequiredRole = 'User' OR @Role = 'Admin')
            ORDER BY [Order], Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Role", role);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var menus = new List<Menu>();
        while (await reader.ReadAsync())
        {
            menus.Add(MapReaderToMenu(reader));
        }
        
        return menus;
    }

    public async Task<IEnumerable<Menu>> GetActiveMenusAsync()
    {
        const string query = @"
            SELECT Id, Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt, UpdatedAt
            FROM Menus 
            WHERE IsActive = 1 
            ORDER BY [Order], Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var menus = new List<Menu>();
        while (await reader.ReadAsync())
        {
            menus.Add(MapReaderToMenu(reader));
        }
        
        return menus;
    }

    public async Task<Menu?> GetByIdAsync(int id)
    {
        const string query = @"
            SELECT Id, Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt, UpdatedAt
            FROM Menus 
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapReaderToMenu(reader);
        }
        
        return null;
    }

    public async Task<int> CreateAsync(Menu menu)
    {
        const string query = @"
            INSERT INTO Menus (Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt)
            VALUES (@Name, @Description, @Icon, @Url, @Controller, @Action, @Order, @IsActive, @RequiredRole, @MenuType, @ParentId, @CreatedAt);
            SELECT SCOPE_IDENTITY();";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        command.Parameters.AddWithValue("@Name", menu.Name);
        command.Parameters.AddWithValue("@Description", (object?)menu.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@Icon", menu.Icon);
        command.Parameters.AddWithValue("@Url", menu.Url);
        command.Parameters.AddWithValue("@Controller", (object?)menu.Controller ?? DBNull.Value);
        command.Parameters.AddWithValue("@Action", (object?)menu.Action ?? DBNull.Value);
        command.Parameters.AddWithValue("@Order", menu.Order);
        command.Parameters.AddWithValue("@IsActive", menu.IsActive);
        command.Parameters.AddWithValue("@RequiredRole", menu.RequiredRole);
        command.Parameters.AddWithValue("@MenuType", menu.MenuType);
        command.Parameters.AddWithValue("@ParentId", (object?)menu.ParentId ?? DBNull.Value);
        command.Parameters.AddWithValue("@CreatedAt", menu.CreatedAt);
        
        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Menu menu)
    {



        const string query = @"
            UPDATE Menus 
            SET Name = @Name, Description = @Description, Icon = @Icon, Url = @Url, 
                Controller = @Controller, [Action] = @Action, [Order] = @Order, 
                IsActive = @IsActive, RequiredRole = @RequiredRole, MenuType = @MenuType,
                ParentId = @ParentId, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        command.Parameters.AddWithValue("@Id", menu.Id);
        command.Parameters.AddWithValue("@Name", menu.Name);
        command.Parameters.AddWithValue("@Description", (object?)menu.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@Icon", menu.Icon);
        command.Parameters.AddWithValue("@Url", menu.Url);
        command.Parameters.AddWithValue("@Controller", (object?)menu.Controller ?? DBNull.Value);
        command.Parameters.AddWithValue("@Action", (object?)menu.Action ?? DBNull.Value);
        command.Parameters.AddWithValue("@Order", menu.Order);
        command.Parameters.AddWithValue("@IsActive", menu.IsActive);
        command.Parameters.AddWithValue("@RequiredRole", menu.RequiredRole);
        command.Parameters.AddWithValue("@MenuType", menu.MenuType);
        command.Parameters.AddWithValue("@ParentId", (object?)menu.ParentId ?? DBNull.Value);
        command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string query = "DELETE FROM Menus WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<IEnumerable<Menu>> GetParentMenusAsync()
    {
        const string query = @"
            SELECT Id, Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt, UpdatedAt
            FROM Menus 
            WHERE ParentId IS NULL AND IsActive = 1
            ORDER BY [Order], Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var menus = new List<Menu>();
        while (await reader.ReadAsync())
        {
            menus.Add(MapReaderToMenu(reader));
        }
        
        return menus;
    }

    public async Task<IEnumerable<Menu>> GetChildMenusAsync(int parentId)
    {
        const string query = @"
            SELECT Id, Name, Description, Icon, Url, Controller, [Action], [Order], IsActive, RequiredRole, MenuType, ParentId, CreatedAt, UpdatedAt
            FROM Menus 
            WHERE ParentId = @ParentId AND IsActive = 1
            ORDER BY [Order], Name";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@ParentId", parentId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        var menus = new List<Menu>();
        while (await reader.ReadAsync())
        {
            menus.Add(MapReaderToMenu(reader));
        }
        
        return menus;
    }

    private static Menu MapReaderToMenu(SqlDataReader reader)
    {
        return new Menu
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
            Icon = reader.GetString(reader.GetOrdinal("Icon")),
            Url = reader.GetString(reader.GetOrdinal("Url")),
            Controller = reader.IsDBNull(reader.GetOrdinal("Controller")) ? null : reader.GetString(reader.GetOrdinal("Controller")),
            Action = reader.IsDBNull(reader.GetOrdinal("Action")) ? null : reader.GetString(reader.GetOrdinal("Action")),
            Order = reader.GetInt32(reader.GetOrdinal("Order")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            RequiredRole = reader.GetString(reader.GetOrdinal("RequiredRole")),
            MenuType = reader.GetString(reader.GetOrdinal("MenuType")),
            ParentId = reader.IsDBNull(reader.GetOrdinal("ParentId")) ? null : reader.GetInt32(reader.GetOrdinal("ParentId")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
        };
    }
} 