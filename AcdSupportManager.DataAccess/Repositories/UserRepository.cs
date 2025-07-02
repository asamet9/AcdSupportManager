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

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role, Theme
            FROM Users 
            ORDER BY FullName, UserName";

        return await ExecuteReaderAsync(sql, MapUser);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role, Theme
            FROM Users 
            WHERE Id = @Id";

        return await ExecuteReaderSingleAsync(sql, MapUser, 
            new SqlParameter("@Id", id));
    }

    public async Task<User?> GetByUserNameAsync(string userName)
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role, Theme
            FROM Users 
            WHERE UserName = @UserName AND IsActive = 1";

        return await ExecuteReaderSingleAsync(sql, MapUser, 
            new SqlParameter("@UserName", userName));
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT Id, UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role, Theme
            FROM Users 
            WHERE Email = @Email AND IsActive = 1";

        return await ExecuteReaderSingleAsync(sql, MapUser, 
            new SqlParameter("@Email", email));
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO Users (UserName, Email, PasswordHash, FullName, CreatedAt, IsActive, Role, Theme)
            VALUES (@UserName, @Email, @PasswordHash, @FullName, @CreatedAt, @IsActive, @Role, @Theme);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@UserName", user.UserName),
            new SqlParameter("@Email", user.Email),
            new SqlParameter("@PasswordHash", user.PasswordHash),
            new SqlParameter("@FullName", user.FullName),
            new SqlParameter("@CreatedAt", user.CreatedAt),
            new SqlParameter("@IsActive", user.IsActive),
            new SqlParameter("@Role", user.Role),
            new SqlParameter("@Theme", user.Theme));

        return id;
    }

    public async Task<bool> UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE Users 
            SET UserName = @UserName, Email = @Email, PasswordHash = @PasswordHash, 
                FullName = @FullName, IsActive = @IsActive, Role = @Role, Theme = @Theme
            WHERE Id = @Id";

        var rowsAffected = await ExecuteNonQueryAsync(sql,
            new SqlParameter("@Id", user.Id),
            new SqlParameter("@UserName", user.UserName),
            new SqlParameter("@Email", user.Email),
            new SqlParameter("@PasswordHash", user.PasswordHash),
            new SqlParameter("@FullName", user.FullName),
            new SqlParameter("@IsActive", user.IsActive),
            new SqlParameter("@Role", user.Role),
            new SqlParameter("@Theme", user.Theme));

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

    public async Task<bool> IsUsernameAvailableAsync(string username, int? excludeUserId = null)
    {
        const string sql = @"
            SELECT COUNT(1) 
            FROM Users 
            WHERE UserName = @UserName AND IsActive = 1 AND (@ExcludeUserId IS NULL OR Id != @ExcludeUserId)";

        var count = await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@UserName", username),
            new SqlParameter("@ExcludeUserId", (object?)excludeUserId ?? DBNull.Value));

        return count == 0;
    }

    public async Task<bool> IsEmailAvailableAsync(string email, int? excludeUserId = null)
    {
        const string sql = @"
            SELECT COUNT(1) 
            FROM Users 
            WHERE Email = @Email AND IsActive = 1 AND (@ExcludeUserId IS NULL OR Id != @ExcludeUserId)";

        var count = await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@Email", email),
            new SqlParameter("@ExcludeUserId", (object?)excludeUserId ?? DBNull.Value));

        return count == 0;
    }

    public async Task<bool> UpdateThemeAsync(int userId, string theme)
    {
        const string sql = @"
            UPDATE Users 
            SET Theme = @Theme
            WHERE Id = @UserId";

        var rowsAffected = await ExecuteNonQueryAsync(sql,
            new SqlParameter("@UserId", userId),
            new SqlParameter("@Theme", theme));

        return rowsAffected > 0;
    }

    public async Task<int> GetUserUploadCountAsync(int userId)
    {
        const string sql = @"
            SELECT COUNT(1) 
            FROM DeployFiles 
            WHERE UploadedByUserId = @UserId";

        return await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@UserId", userId));
    }

    public async Task<long> GetUserUploadSizeAsync(int userId)
    {
        const string sql = @"
            SELECT ISNULL(SUM(FileSizeInBytes), 0) 
            FROM DeployFiles 
            WHERE UploadedByUserId = @UserId";

        return await ExecuteScalarAsync<long>(sql,
            new SqlParameter("@UserId", userId));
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
            Role = reader.GetString(reader.GetOrdinal("Role")),
            Theme = reader.IsDBNull(reader.GetOrdinal("Theme")) ? "default" : reader.GetString(reader.GetOrdinal("Theme"))
        };
    }
} 