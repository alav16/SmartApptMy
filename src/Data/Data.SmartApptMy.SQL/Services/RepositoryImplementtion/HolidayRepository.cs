using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.DB;
using Data.SmartApptMy.SQL.Models;
using Microsoft.Data.SqlClient;

namespace Data.SmartApptMy.SQL.Services.RepositoryImplementtion
{
    public class HolidayRepository : BaseRepository, IHolidayRepository
    {
        public HolidayRepository(IDbConnectionFactory _connectionFactory) : base(_connectionFactory) { }

        public virtual async Task<IEnumerable<data_Holiday>> GetAllAsync(int businessId)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId)
            };

            return await ExecuteReaderAsync(
                "core.HolidayGetAll",
                reader => new data_Holiday
                {
                    HolidayId = reader.GetInt32("HolidayId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    HolidayDate = reader.GetDateTime("HolidayDate"),
                    Reason = reader.IsDBNull("Reason") ? null : reader.GetString("Reason")
                },
                parameters);
        }

        public virtual async Task<data_Holiday?> GetByIdAsync(int id)
        {
            var parameters = new[] {
                new SqlParameter("HolidayId", id)
            };
            var res = await ExecuteReaderAsync(
                "core.HolidayGetById",
                reader => new data_Holiday
                {
                    HolidayId = reader.GetInt32("HolidayId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    HolidayDate = reader.GetDateTime("HolidayDate"),
                    Reason = reader.IsDBNull("Reason") ? null : reader.GetString("Reason")
                },
                parameters);

            return res.FirstOrDefault();
                
        }

        public virtual async Task<int> CreateAsync(data_Holiday holiday)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", holiday.BusinessId),
                new SqlParameter("@HolidayDate", holiday.HolidayDate),
                new SqlParameter("@Reason", holiday.Reason)
            };
            var newId = await ExecuteScalarAsync<int>("core.HolidayCreate", parameters);

            return newId;
        }

        public virtual async Task<data_Holiday> UpdateAsync(data_Holiday holiday)
        {
            var parameters = new[]
            {
                new SqlParameter("@HolidayId", holiday.HolidayId),
                new SqlParameter("@BusinessId", holiday.BusinessId),
                new SqlParameter("@HolidayDate", holiday.HolidayDate),
                new SqlParameter("@Reason", holiday.Reason ?? (object)DBNull.Value)
            };

            var updated = await ExecuteReaderAsync(
                "core.HolidayUpdate",
                reader => new data_Holiday 
                {
                    HolidayId = reader.GetInt32("HolidayId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    HolidayDate = reader.GetDateTime("HolidayDate").Date,
                    Reason = reader.IsDBNull("Reason") ? null : reader.GetString("Reason")
                },
                parameters);

            return updated.FirstOrDefault()
                ?? throw new InvalidOperationException("Holiday not found after update");
            
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@HolidayId", id)
            };

            int? res = await ExecuteScalarAsync<int>("core.HolidayDelete", parameters);

            return res.GetValueOrDefault() == 1;
        }

        public virtual async Task<IEnumerable<data_Holiday>> GetHolidaysByDateRangeAsync(int businessId, DateOnly startDate, DateOnly endDate)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId),
                new SqlParameter("@StartDate", startDate.ToDateTime(TimeOnly.MinValue)),
                new SqlParameter("@EndDate", endDate.ToDateTime(TimeOnly.MinValue))
            };

            return await ExecuteReaderAsync(
                "core.GetHolidaysByDateRange",
                reader => new data_Holiday
                {
                    HolidayId = reader.GetInt32("HolidayId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    HolidayDate = reader.GetDateTime("HolidayDate"),
                    Reason = reader.IsDBNull("Reason") ? null : reader.GetString("Reason")
                },
                parameters);
           
        }
    }
}
