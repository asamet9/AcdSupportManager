using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;
using System.IO.Enumeration;

namespace AcdSupportManager.DataAccess.Repositories;

public class DocumentFileRepository : BaseRepository, IDocumentFileRepository
{
    public DocumentFileRepository(SqlConnectionFactory connectionFactory) : base(connectionFactory)
    {
    }

    public async Task<IEnumerable<DocumentFile>> GetFilesByCustomerIdAsync(int customerId)
    {
        const string sql = @"
            SELECT 
                df.Id, 
                df.FileName, 
                df.FilePath, 
                df.UploadedAt, 
                df.CustomerId, 
                df.UploadedByUserId,
                c.CustomersName as CustomerName,
                c.Company as Company,
                u.Username as UploadedByUserName,
                df.FileSizeInBytes,
                CASE 
                    WHEN df.FileSizeInBytes IS NULL THEN NULL
                    WHEN df.FileSizeInBytes < 1024 THEN CAST(df.FileSizeInBytes AS VARCHAR) + ' B'
                    WHEN df.FileSizeInBytes < 1024 * 1024 THEN FORMAT(df.FileSizeInBytes / 1024.0, 'N2') + ' KB'
                    WHEN df.FileSizeInBytes < 1024 * 1024 * 1024 THEN FORMAT(df.FileSizeInBytes / (1024.0 * 1024.0), 'N2') + ' MB'
                    ELSE FORMAT(df.FileSizeInBytes / (1024.0 * 1024.0 * 1024.0), 'N2') + ' GB'
                END as FileSizeFormatted
            FROM DocumentFiles df
            LEFT JOIN Customers c ON df.CustomerId = c.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.CustomerId = @CustomerId AND df.IsDeleted = 0
            ORDER BY df.UploadedAt DESC";

        return await ExecuteReaderAsync(sql, MapDocumentFile,
            new SqlParameter("@CustomerId", customerId));
    }

    public async Task<DocumentFile?> GetFileByIdAsync(int fileId)
    {
        const string sql = @"
            SELECT 
                df.Id, 
                df.FileName, 
                df.FilePath, 
                df.UploadedAt, 
                df.CustomerId, 
                df.UploadedByUserId,
                c.CustomersName as CustomerName,
                c.Company as Company,
                u.Username as UploadedByUserName,
                df.FileSizeInBytes,
                CASE 
                    WHEN df.FileSizeInBytes IS NULL THEN NULL
                    WHEN df.FileSizeInBytes < 1024 THEN CAST(df.FileSizeInBytes AS VARCHAR) + ' B'
                    WHEN df.FileSizeInBytes < 1024 * 1024 THEN FORMAT(df.FileSizeInBytes / 1024.0, 'N2') + ' KB'
                    WHEN df.FileSizeInBytes < 1024 * 1024 * 1024 THEN FORMAT(df.FileSizeInBytes / (1024.0 * 1024.0), 'N2') + ' MB'
                    ELSE FORMAT(df.FileSizeInBytes / (1024.0 * 1024.0 * 1024.0), 'N2') + ' GB'
                END as FileSizeFormatted
            FROM DocumentFiles df
            LEFT JOIN Customers c ON df.CustomerId = c.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.Id = @Id AND df.IsDeleted = 0";

        return await ExecuteReaderSingleAsync(sql, MapDocumentFile, new SqlParameter("@Id", fileId));
    }

    public async Task<int> UploadFileAsync(DocumentFile file)
    {
       const string sql = @"
            INSERT INTO DocumentFiles (FileName, FilePath, UploadedAt, CustomerId, UploadedByUserId, FileSizeInBytes)
            VALUES (@FileName, @FilePath, @UploadedAt, @CustomerId, @UploadedByUserId, @FileSizeInBytes);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await ExecuteScalarAsync<int>(sql,
            new SqlParameter("@FileName", file.FileName),
            new SqlParameter("@FilePath", file.FilePath),
            new SqlParameter("@UploadedAt", file.UploadedAt),
            new SqlParameter("@CustomerId", file.CustomerId),
            new SqlParameter("@UploadedByUserId", file.UploadedByUserId),
            new SqlParameter("@FileSizeInBytes", (object?)file.FileSizeInBytes ?? DBNull.Value)
        );

        return id;
    }

    public async Task<bool> DeleteFileAsync(int fileId)
    {

        const string sql = @"UPDATE DocumentFiles SET IsDeleted = 1 WHERE Id = @Id";

        var rowsAffected = await ExecuteNonQueryAsync(sql,new SqlParameter("@Id",fileId));

        return rowsAffected > 0;


    }

    public async Task<bool> FileExistsAsync(int fileId)
    {
        const string sql = @"SELECT COUNT(1) FROM DocumentFiles WHERE Id = @Id";

        var count = await ExecuteScalarAsync<int>(sql, new SqlParameter("@Id", fileId));

        return count > 0;
    }

    public async Task<IEnumerable<DocumentFile>> GetAllFilesAsync()
    {
        const string sql = @"
            SELECT 
                df.Id, 
                df.FileName, 
                df.FilePath, 
                df.UploadedAt, 
                df.CustomerId, 
                df.UploadedByUserId,
                c.CustomersName as CustomerName,
                c.Company as Company,
                u.Username as UploadedByUserName,
                df.FileSizeInBytes,
                CASE 
                    WHEN df.FileSizeInBytes IS NULL THEN NULL
                    WHEN df.FileSizeInBytes < 1024 THEN CAST(df.FileSizeInBytes AS VARCHAR) + ' B'
                    WHEN df.FileSizeInBytes < 1024 * 1024 THEN FORMAT(df.FileSizeInBytes / 1024.0, 'N2') + ' KB'
                    WHEN df.FileSizeInBytes < 1024 * 1024 * 1024 THEN FORMAT(df.FileSizeInBytes / (1024.0 * 1024.0), 'N2') + ' MB'
                    ELSE FORMAT(df.FileSizeInBytes / (1024.0 * 1024.0 * 1024.0), 'N2') + ' GB'
                END as FileSizeFormatted
            FROM DocumentFiles df
            LEFT JOIN Customers c ON df.CustomerId = c.Id
            LEFT JOIN Users u ON df.UploadedByUserId = u.Id
            WHERE df.IsDeleted = 0
            ORDER BY df.UploadedAt DESC";

        return await ExecuteReaderAsync(sql, MapDocumentFile);
    }

   private static DocumentFile MapDocumentFile(SqlDataReader reader)
   {
       return new DocumentFile
       {
           Id = reader.GetInt32(reader.GetOrdinal("Id")),
           FileName = reader.GetString(reader.GetOrdinal("FileName")),
           FilePath = reader.GetString(reader.GetOrdinal("FilePath")),
           UploadedAt = reader.GetDateTime(reader.GetOrdinal("UploadedAt")),
           CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
           UploadedByUserId = reader.GetInt32(reader.GetOrdinal("UploadedByUserId")),
           CustomerName = reader.IsDBNull(reader.GetOrdinal("CustomerName")) ? string.Empty : reader.GetString(reader.GetOrdinal("CustomerName")),
           Company = reader.IsDBNull(reader.GetOrdinal("Company")) ? string.Empty : reader.GetString(reader.GetOrdinal("Company")),
           UploadedByUserName = reader.IsDBNull(reader.GetOrdinal("UploadedByUserName")) ? string.Empty : reader.GetString(reader.GetOrdinal("UploadedByUserName")),
           FileSizeInBytes = reader.IsDBNull(reader.GetOrdinal("FileSizeInBytes")) ? null : reader.GetInt64(reader.GetOrdinal("FileSizeInBytes")),
           FileSizeFormatted = reader.IsDBNull(reader.GetOrdinal("FileSizeFormatted")) ? null : reader.GetString(reader.GetOrdinal("FileSizeFormatted"))
       };
   }
}