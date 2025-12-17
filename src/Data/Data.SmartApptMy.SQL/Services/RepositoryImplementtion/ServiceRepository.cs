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
    public class ServiceRepository : BaseRepository, IServiceRepository
    {
        public ServiceRepository(IDbConnectionFactory connectionFactory) : base(connectionFactory) { }


        public virtual async Task<IEnumerable<data_ServiceEntity>> GetAllAsync(int businessId)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId)
            };

            return await ExecuteReaderAsync(
                "core.ServiceGetAll",
                reader => new data_ServiceEntity
                {
                    ServiceId = reader.GetInt32("ServiceId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    Name = reader.GetString("Name"),
                    DurationMin = reader.GetInt32("DurationMin"),
                    Price = reader.GetDecimal("Price"),
                    IsActive = reader.GetBoolean("IsActive")
                },
                parameters);
        }

        public virtual async Task<data_ServiceEntity?> GetByIdAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@ServiceId", id)
            };
            var result = await ExecuteReaderAsync(
                "core.ServiceGetById",
                reader => new data_ServiceEntity
                {
                    ServiceId = reader.GetInt32("ServiceId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    Name = reader.GetString("Name"),
                    DurationMin = reader.GetInt32("DurationMin"),
                    Price = reader.GetDecimal("Price"),
                    IsActive = reader.GetBoolean("IsActive")
                },
                parameters);
            return result.FirstOrDefault();
        }

        public virtual async Task<int> CreateAsync(data_ServiceEntity serviceModel)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", serviceModel.BusinessId),
                new SqlParameter("@Name", serviceModel.Name),
                new SqlParameter("@DurationMin", serviceModel.DurationMin),
                new SqlParameter("@Price", serviceModel.Price),
                new SqlParameter("@IsActive", serviceModel.IsActive)
               
            };

            var newId = await ExecuteScalarAsync<int>("core.ServiceCreate", parameters);
            return newId;
        }

        public virtual async Task<data_ServiceEntity> UpdateAsync(data_ServiceEntity serviceModel)
        {
            var parameters = new[]
            {
                new SqlParameter("@ServiceId", serviceModel.ServiceId),
                new SqlParameter("@BusinessId", serviceModel.BusinessId),
                new SqlParameter("@Name", serviceModel.Name ?? (object)DBNull.Value),
                new SqlParameter("@DurationMin", serviceModel.DurationMin > 0 ? serviceModel.DurationMin : DBNull.Value),
                new SqlParameter("@Price", serviceModel.Price),
                new SqlParameter("@IsActive", serviceModel.IsActive)
            };

            var updated = await ExecuteReaderAsync(
                "core.ServiceUpdate",
                reader => new data_ServiceEntity
                {
                    ServiceId = reader.GetInt32("ServiceId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    Name = reader.GetString("Name"),
                    DurationMin = reader.GetInt32("DurationMin"),
                    Price = reader.GetDecimal("Price"),
                    IsActive = reader.GetBoolean("IsActive")
                },
                parameters);

            return updated.FirstOrDefault()
                ?? throw new InvalidOperationException("Service not found after update");

        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@ServiceId", id)
            };

            int? resCode = await ExecuteScalarAsync<int>("core.ServiceDelete", parameters);

            return resCode.GetValueOrDefault() == 1;
           
        }
    }
}
