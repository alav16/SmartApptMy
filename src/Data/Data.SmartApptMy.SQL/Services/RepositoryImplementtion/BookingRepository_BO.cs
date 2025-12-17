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
    public class BookingRepository_BO : BaseRepository, IBookingRepository_BO
    {
        public BookingRepository_BO(IDbConnectionFactory _connectionFactory) : base(_connectionFactory) { }

        public virtual async Task<IEnumerable<data_Booking>> GetAllAsync(int businessId)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", businessId)
            };

            return await ExecuteReaderAsync(
                "core.BookingGetAll",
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
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc"),
                    UpdatedAtUtc = reader.IsDBNull("UpdatedAtUtc") ? null : reader.GetDateTime("UpdatedAtUtc")
                },
                parameters);
        }

        public virtual async Task<data_Booking?> GetByIdAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@BookingId", id)
            };

            var result = await ExecuteReaderAsync(
                "core.BookingGetById",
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
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc"),
                    UpdatedAtUtc = reader.IsDBNull("UpdatedAtUtc") ? null : reader.GetDateTime("UpdatedAtUtc")
                },
                parameters);

            return result.FirstOrDefault();
        }

        public virtual async Task<int> CreateAsync(data_Booking booking)
        {
            var parameters = new[]
            {
                new SqlParameter("@BusinessId", booking.BusinessId),
                new SqlParameter("@ServiceId", booking.ServiceId),
                new SqlParameter("@CustomerId", booking.CustomerId),
                new SqlParameter("@StartAtUtc", booking.StartAtUtc),
                new SqlParameter("@EndAtUtc", booking.EndAtUtc),
                new SqlParameter("@Status", booking.Status ?? (object)DBNull.Value),
                new SqlParameter("@Notes", booking.Notes ?? (object)DBNull.Value)
        };

            var newId = await ExecuteScalarAsync<int>("core.BookingCreate", parameters);
            return newId;
        }

        public virtual async Task<data_Booking> UpdateAsync(data_Booking booking)
        {
            var parameters = new[]
            {
                new SqlParameter("@BookingId", booking.BookingId),
                new SqlParameter("@BusinessId", booking.BusinessId),
                new SqlParameter("@ServiceId", booking.ServiceId),
                new SqlParameter("@CustomerId", booking.CustomerId),
                new SqlParameter("@StartAtUtc", booking.StartAtUtc),
                new SqlParameter("@EndAtUtc", booking.EndAtUtc),
                new SqlParameter("@Status", booking.Status ?? (object)DBNull.Value),
                new SqlParameter("@Notes", booking.Notes ?? (object)DBNull.Value)
            };

            var updatedBookings = await ExecuteReaderAsync("core.BookingUpdate",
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
                    CreatedAtUtc = reader.GetDateTime("CreatedAtUtc"),
                    UpdatedAtUtc = reader.IsDBNull("UpdatedAtUtc") ? null : reader.GetDateTime("UpdatedAtUtc")
                },
                parameters);

            return updatedBookings.FirstOrDefault()
                ?? throw new InvalidOperationException("Booking not found after update");
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var parameters = new[]
            {
                new SqlParameter("@BookingId", id)
            };

            int? res = await ExecuteScalarAsync<int>("core.BookingDelete", parameters);
            return res.GetValueOrDefault() == 1;
        }
    }
}
