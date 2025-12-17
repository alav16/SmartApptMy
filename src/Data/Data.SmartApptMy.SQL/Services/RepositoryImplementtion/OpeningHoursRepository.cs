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
    public class OpeningHoursRepository : BaseRepository, IOpeningHoursRepository
    {
        public OpeningHoursRepository(IDbConnectionFactory _connectionFactory) : base(_connectionFactory) { }

        public virtual async Task<IEnumerable<data_OpeningHours>> GetAllAsync(int businessId)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId)
            };

            return await ExecuteReaderAsync(
                "core.OpeningHoursGetAll",
                reader => new data_OpeningHours
                {
                    OpeningHoursId = reader.GetInt32("OpeningHoursId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    DayOfWeek = reader.GetByte("DayOfWeek"),
                    OpenTime = reader.GetTimeSpan(reader.GetOrdinal("OpenTime")) ,
                    CloseTime = reader.GetTimeSpan(reader.GetOrdinal("CloseTime"))
                },
                parameters);
        }

        public virtual async Task<data_OpeningHours?> GetByIdAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@OpeningHoursId", id)
            };
            var result = await ExecuteReaderAsync(
                "core.OpeningHoursGetById",
                reader => new data_OpeningHours
                {
                    OpeningHoursId = reader.GetInt32("OpeningHoursId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    DayOfWeek = reader.GetByte("DayOfWeek"),
                    OpenTime = reader.GetTimeSpan(reader.GetOrdinal("OpenTime")),
                    CloseTime = reader.GetTimeSpan(reader.GetOrdinal("CloseTime"))
                },
                parameters);
            return result.FirstOrDefault();
        }

        public virtual async Task<int> CreateAsync(data_OpeningHours openingHours)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", openingHours.BusinessId),
                new SqlParameter("@DayOfWeek", openingHours.DayOfWeek),
                new SqlParameter("@OpenTime", openingHours.OpenTime),
                new SqlParameter("@CloseTime", openingHours.CloseTime)
            };

            var newId = await ExecuteScalarAsync<int>("core.OpeningHoursCreate", parameters);
            return newId;
        }

        public virtual async Task<data_OpeningHours> UpdateAsync(data_OpeningHours openingHours)
        {
            var parameters = new[]
            {
                new SqlParameter("@OpeningHoursId", openingHours.OpeningHoursId),
                new SqlParameter("@BusinessId", openingHours.BusinessId),
                new SqlParameter("@DayOfWeek", openingHours.DayOfWeek),
                new SqlParameter("@OpenTime", openingHours.OpenTime),
                new SqlParameter("@CloseTime", openingHours.CloseTime),
                
            };

            var updated = await ExecuteReaderAsync(
                "core.OpeningHoursUpdate",
                reader => new data_OpeningHours
                {
                    OpeningHoursId = reader.GetInt32("OpeningHoursId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    DayOfWeek = reader.GetByte("DayOfWeek"),
                    OpenTime = reader.GetTimeSpan(reader.GetOrdinal("OpenTime")),
                    CloseTime = reader.GetTimeSpan(reader.GetOrdinal("CloseTime"))
                },
                parameters);

            return updated.FirstOrDefault()
                ?? throw new InvalidOperationException("Opening hours not found for the specified business and day.");
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@OpeningHoursId", id)
            };

            int? res = await ExecuteScalarAsync<int>("core.OpeningHoursDelete", parameters);
            return res.GetValueOrDefault() == 1;
        }

        public virtual async Task<data_OpeningHours> GetByBusinessAndDayAsync(int businessId, byte dayOfWeek)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId),
                new SqlParameter("@DayOfWeek", dayOfWeek)
            };
            var res = await ExecuteReaderAsync(
                "core.OpeningHoursGetByBusinessAndDay",
                reader => new data_OpeningHours
                {
                    OpeningHoursId = reader.GetInt32("OpeningHoursId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    DayOfWeek = reader.GetByte("DayOfWeek"),
                    OpenTime = reader.GetTimeSpan(reader.GetOrdinal("OpenTime")),
                    CloseTime = reader.GetTimeSpan(reader.GetOrdinal("CloseTime"))
                },
                parameters);
            return res.FirstOrDefault()
                ?? throw new InvalidOperationException("Opening hours not found after update");
        }
    }
}
