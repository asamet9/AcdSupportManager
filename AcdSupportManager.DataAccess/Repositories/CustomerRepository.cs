using Microsoft.Data.SqlClient;
using AcdSupportManager.Core.Entities;
using AcdSupportManager.Core.Interfaces.Repositories;
using AcdSupportManager.DataAccess.ConnectionFactory;

namespace AcdSupportManager.DataAccess.Repositories
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(SqlConnectionFactory connectionFactory) : base(connectionFactory)
        {
        }

        // 1. Temel CRUD İşlemleri
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
        
            const string sql =  @"
                SELECT Id, Company, CustomersName, IsActive, CreatedAt, Representative, PhoneNumber
                FROM Customers 
                WHERE IsActive = 1
                ORDER BY CustomersName, Company";

            return await ExecuteReaderAsync(sql, MapCustomer);

        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            const string sql = @"     SELECT Id, Company, CustomersName, IsActive, CreatedAt, Representative, PhoneNumber
        FROM Customers
        WHERE Id = @Id AND IsActive = 1";

        var customers = await ExecuteReaderAsync(sql, MapCustomer, new SqlParameter("@Id", id));
        return customers.FirstOrDefault();

        }

        public async Task<int> CreateAsync(Customer customer)
        {
            const string sql = @"
        INSERT INTO Customers (Company, CustomersName, IsActive, CreatedAt, Representative, PhoneNumber)
        VALUES (@Company, @CustomersName, @IsActive, @CreatedAt, @Representative, @PhoneNumber);
        SELECT CAST(SCOPE_IDENTITY() as int);";

     var id = await ExecuteScalarAsync<int>(sql,
        new SqlParameter("@Company", customer.Company),
        new SqlParameter("@CustomersName", customer.CustomersName),
        new SqlParameter("@IsActive", customer.IsActive),
        new SqlParameter("@CreatedAt", customer.CreatedAt),
        new SqlParameter("@Representative", (object?)customer.Representative ?? DBNull.Value),
        new SqlParameter("@PhoneNumber", (object?)customer.PhoneNumber ?? DBNull.Value)
    );

        return id;

        }

        public async Task<bool> UpdateAsync(Customer customer)
        {
           const string sql = @"     UPDATE Customers
        SET Company = @Company,
            CustomersName = @CustomersName,
            IsActive = @IsActive,
            Representative = @Representative,
            PhoneNumber = @PhoneNumber
        WHERE Id = @Id";

            var rowsAffected = await ExecuteNonQueryAsync(sql,
                new SqlParameter("@Id", customer.Id),
        new SqlParameter("@Company", customer.Company),
        new SqlParameter("@CustomersName", customer.CustomersName),
        new SqlParameter("@IsActive", customer.IsActive),
        new SqlParameter("@Representative", (object?)customer.Representative ?? DBNull.Value),
        new SqlParameter("@PhoneNumber", (object?)customer.PhoneNumber ?? DBNull.Value)
    );

            return rowsAffected > 0;

        }

        public async Task<bool> DeleteAsync(int id)
        {

            const string sql = @"UPADTE Customers SET IsActive = 0 WHERE Id= @Id";

            var rowsAffected = await ExecuteNonQueryAsync(sql,
                new SqlParameter("@Id", id));

            return rowsAffected > 0;
        }

        // 2. Özel Sorgular
        public async Task<Customer?> GetByCompanyAsync(string company)
        {
           
            const string sql = @" SELECT Id, Company, CustomersName, IsActive, CreatedAt, Representative, PhoneNumber
        FROM Customers
        WHERE Company = @Company AND IsActive = 1";

        return await ExecuteReaderSingleAsync(sql, MapCustomer, new SqlParameter("@Company", company));
        }

        public async Task<bool> IsNameAvailableAsync(string Cname, int? excludeCustomerId)
        {
           
            const string sql = @"      SELECT COUNT(1)
        FROM Customers
        WHERE CustomersName = @CustomersName
          AND (@ExcludeCustomerId IS NULL OR Id != @ExcludeCustomerId)";


            var count = await ExecuteScalarAsync<int>(sql,
                new SqlParameter("@CustomersName", Cname),
                new SqlParameter("@ExcludeCustomerId",(object?)excludeCustomerId ?? DBNull.Value)
                );
            return count == 0;
        }

        private static Customer MapCustomer(SqlDataReader reader)
        {
            return new Customer
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Company = reader.GetString(reader.GetOrdinal("Company")),
                CustomersName = reader.GetString(reader.GetOrdinal("CustomersName")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                Representative = reader.IsDBNull(reader.GetOrdinal("Representative")) ? null : reader.GetString(reader.GetOrdinal("Representative")),
                PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber"))
            };
        }
    }
}


