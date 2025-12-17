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
    public class BusinessRepository : BaseRepository, IBusinessRepository
    {
        public BusinessRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }

        public virtual async Task<IEnumerable<data_BusinessEntity>> GetAllAsync()
        {

            return await ExecuteReaderAsync(
                "core.BusinessGetAll",
                reader => new data_BusinessEntity
                {
                    BusinessId = reader.GetInt32("BusinessId"),
                    Name = reader.GetString("Name"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                    TimeZone = reader.GetString("TimeZone"),
                    SettingsJson = reader.IsDBNull("SettingsJson") ? null : reader.GetString("SettingsJson"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                null);
        }

        public virtual async Task<data_BusinessEntity?> GetByIdAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", id)
            };
            var result =  await ExecuteReaderAsync(
                "core.BusinessGetById",
                reader => new data_BusinessEntity
                {
                    BusinessId = reader.GetInt32("BusinessId"),
                    Name = reader.GetString("Name"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                    TimeZone = reader.GetString("TimeZone"),
                    SettingsJson = reader.IsDBNull("SettingsJson") ? null : reader.GetString("SettingsJson"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                parameters);
            return result.FirstOrDefault();
        }

        public virtual async Task<int> CreateAsync(data_BusinessEntity business)
        {
            var parameters = new[]
            {
                new SqlParameter("@Name", business.Name),
                new SqlParameter("@Email", (object?)business.Email ?? DBNull.Value),
                new SqlParameter("@Phone", (object?)business.Phone ?? DBNull.Value),
                new SqlParameter("@TimeZone", business.TimeZone),
                new SqlParameter("@SettingsJson", (object?)business.SettingsJson ?? DBNull.Value)
            };

            var newId = await ExecuteScalarAsync<int>("core.BusinessCreate", parameters);
            return newId;
        }

        public virtual async Task<data_BusinessEntity> UpdateAsync(data_BusinessEntity business)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", business.BusinessId),
                new SqlParameter("@Name", business.Name ?? (object)DBNull.Value),
                new SqlParameter("@Email", business.Email ?? (object)DBNull.Value),
                new SqlParameter("@Phone", business.Phone ??(object) DBNull.Value),
                new SqlParameter("@TimeZone", business.TimeZone ?? "Asia/Yerevan"),
                new SqlParameter("@SettingsJson", business.SettingsJson ??(object) DBNull.Value),
                
            };

            var updated = await ExecuteReaderAsync(
                "core.BusinessUpdate",
                reader => new data_BusinessEntity
                {
                    BusinessId = reader.GetInt32("BusinessId"),
                    Name = reader.GetString("Name"),
                    Email = reader.IsDBNull("Email") ? null : reader.GetString("Email"),
                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                    TimeZone = reader.GetString("TimeZone"),
                    SettingsJson = reader.IsDBNull("SettingsJson") ? null : reader.GetString("SettingsJson"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                parameters);

            return updated.FirstOrDefault()
                ?? throw new InvalidOperationException("Business not found after update");
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", id)
            };

            int? res = await ExecuteScalarAsync<int>("core.BusinessDelete", parameters);
            return res.GetValueOrDefault() == 1;
        }
    }
}
