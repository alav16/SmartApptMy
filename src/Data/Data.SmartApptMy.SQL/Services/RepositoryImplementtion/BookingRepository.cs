using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.DB;
using Data.SmartApptMy.SQL.Services;
using Microsoft.Data.SqlClient;

namespace Data.SmartApptMy.SQL.Services.RepositoryImplementtion
{
    public class BookingRepository : BaseRepository, IBookingRepository
    {
        public BookingRepository(IDbConnectionFactory _connectionFactory) : base(_connectionFactory) { }

        public virtual async Task<IEnumerable<data_Booking>> GetBookingByDateRangeAsync(int businessId, int serviceId, DateTime startDate, DateTime endDate)
        {
            var parameters = new[]
            {
            new SqlParameter("@BusinessId", businessId),
            new SqlParameter("@ServiceId", serviceId),
            new SqlParameter("@StartDate", startDate),
            new SqlParameter("@EndDate", endDate)
            };

            return await ExecuteReaderAsync(
                "core.BookingGetByDateRange",
                reader => new data_Booking
                {
                    BookingId = reader.GetInt32("BookingId"),
                    ServiceId = reader.GetInt32("ServiceId"),
                    CustomerId = reader.GetInt32("CustomerId"),
                    StartAtUtc = reader.GetDateTime("StartAtUtc"),
                    EndAtUtc = reader.GetDateTime("EndAtUtc"),
                    Status = reader.GetString("Status")
                    //Notes = reader.IsDBNull("Notes") ? null : reader.GetString("Notes")
                },
                parameters);
        }

        public virtual async Task<IEnumerable<data_Booking>> GetCustomerBookingsAsync(int customerId)
        {
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customerId)
            };

            return await ExecuteReaderAsync(
                "core.BookingGetCustomer",
                reader => new data_Booking
                {
                    BookingId = reader.GetInt32("BookingId"),
                    BusinessId = reader.GetInt32("BusinessId"),
                    ServiceId = reader.GetInt32("ServiceId"),
                    CustomerId = reader.GetInt32("CustomerId"),
                    StartAtUtc = reader.GetDateTime("StartAtUtc"),
                    EndAtUtc = reader.GetDateTime("EndAtUtc"),
                    Status = reader.GetString("Status"),
                    Notes = reader.IsDBNull("Notes") ? null : reader.GetString("Notes"),
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc")
                },
                parameters);
        }

        public virtual async Task<int> CancelOldBookingsAsync(int daysOld)
        {
            var parameters = new[]
            {
                new SqlParameter("@DaysOld", daysOld)
            };

            var affected = await ExecuteScalarAsync<int>("core.BookingOldCancel", parameters);
            return affected;
        }

        public virtual async Task UpdateStatusAsync(int bookingId, string newStatus)
        {
            var parameters = new[]
            {
            new SqlParameter("@BookingId", bookingId),
            new SqlParameter("@NewStatus", newStatus)
            };

            await ExecuteNonQueryAsync("core.BookingUpdateStatus", parameters);
        }

    }
}
