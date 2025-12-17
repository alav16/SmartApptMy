using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.DB;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;
using Microsoft.Data.SqlClient;

namespace Data.SmartApptMy.SQL.Services.RepositoryImplementtion
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        public CustomerRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }


        public virtual async Task<IEnumerable<data_Customer>> GetAllAsync(int businessId)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId)
            };

            return await ExecuteReaderAsync(
                "core.CustomerGetAll",
                reader => new data_Customer
                {
                    CustomerId = reader.GetInt32("CustomerId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    FullName = reader.GetString("FullName"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    Phone = reader.IsDBNull("Email") ? null : reader.GetString("Phone"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                parameters);
        }

        public virtual async Task<data_Customer?> GetByIdAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", id)
            };
            var result = await ExecuteReaderAsync(
                "core.CustomerGetById",
                reader => new data_Customer
                {
                    CustomerId = reader.GetInt32("CustomerId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    FullName = reader.GetString("FullName"),
                    Email = reader.GetString("Email"),
                    Phone = reader.GetString("Phone"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                parameters);
            return result.FirstOrDefault();
        }

        public virtual async Task<int> CreateAsync(data_Customer customer)
        {            
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", customer.BusinessId),
                new SqlParameter("@FullName", customer.FullName),
                new SqlParameter("@Email", customer.Email ?? (object)DBNull.Value),
                new SqlParameter("@Phone", customer.Phone ?? (object)DBNull.Value)
            };

            var newId = await ExecuteScalarAsync<int>("core.CustomerCreate", parameters);
            return newId;
        }

        public virtual async Task<data_Customer> UpdateAsync(data_Customer customer)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customer.CustomerId),
                new SqlParameter("@BusinessId", customer.BusinessId),
                new SqlParameter("@FullName", customer.FullName ?? (object)DBNull.Value),
                new SqlParameter("@Email", customer.Email ?? (object)DBNull.Value),
                new SqlParameter("@Phone", customer.Phone ??(object) DBNull.Value)
            };

            var updated = await ExecuteReaderAsync(
               "core.CustomerUpdate",
                reader => new data_Customer
                {
                    CustomerId = reader.GetInt32("CustomerId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    FullName = reader.GetString("FullName"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                parameters);

            return updated.FirstOrDefault()
                ?? throw new InvalidOperationException("Customer not found after update");
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", id)
            };

            int? res = await ExecuteScalarAsync<int>("core.CustomerDelete", parameters);
            return res.GetValueOrDefault() == 1;

        }
    }
    
}
