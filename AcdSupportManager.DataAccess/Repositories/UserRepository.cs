using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;

namespace AcdSupportManager.DataAccess.Repositories;

public class UserRepository : BaseRepository, IUserRepository
{
    public UserRepository(SqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role
            FROM Users 
            WHERE Id = @Id AND IsActive = 1";

        return await ExecuteReaderSingleAsync(sql, MapUser, 
            new SqlParameter("@Id", id));
    }

    public async Task<User?> GetByUserNameAsync(string userName)
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role
            FROM Users 
            WHERE UserName = @UserName AND IsActive = 1";

        return await ExecuteReaderSingleAsync(sql, MapUser, 
            new SqlParameter("@UserName", userName));
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role
            FROM Users 
            WHERE Email = @Email AND IsActive = 1";

        return await ExecuteReaderSingleAsync(sql, MapUser, 
            new SqlParameter("@Email", email));
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role)
            VALUES (@UserName, @Email, @PasswordHash, @FullName, @CreatedAt, @IsActive, @Role);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@UserName", user.UserName),
            new SqlParameter("@Email", user.Email),
            new SqlParameter("@PasswordHash", user.PasswordHash),
            new SqlParameter("@FullName", user.FullName),
            new SqlParameter("@CreatedAt", user.CreatedAt),
            new SqlParameter("@IsActive", user.IsActive),
            new SqlParameter("@Role", user.Role));

        return id;
    }

    public async Task<bool> UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE Users 
            SET UserName = @UserName, Email = @Email, PasswordHash = @PasswordHash, 
                FullName = @FullName, IsActive = @IsActive, Role = @Role
            WHERE Id = @Id";

        var rowsAffected = await ExecuteNonQueryAsync(sql,
            new SqlParameter("@Id", user.Id),
            new SqlParameter("@UserName", user.UserName),
            new SqlParameter("@Email", user.Email),
            new SqlParameter("@PasswordHash", user.PasswordHash),
            new SqlParameter("@FullName", user.FullName),
            new SqlParameter("@IsActive", user.IsActive),
            new SqlParameter("@Role", user.Role));

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "UPDATE Users SET IsActive = 0 WHERE Id = @Id";

        var rowsAffected = await ExecuteNonQueryAsync(sql,
            new SqlParameter("@Id", id));

        return rowsAffected > 0;
    }

    public async Task<bool> ExistsAsync(string userName, string email)
    {
        const string sql = @"
            SELECT COUNT(1) 
            FROM Users 
            WHERE (UserName = @UserName OR Email = @Email) AND IsActive = 1";

        var count = await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@UserName", userName),
            new SqlParameter("@Email", email));

        return count > 0;
    }

    private static User MapUser(SqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            UserName = reader.GetString(reader.GetOrdinal("UserName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            Role = reader.GetString(reader.GetOrdinal("Role"))
        };
    }
} 