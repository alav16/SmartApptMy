using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.Models;


namespace Data.SmartApptMy.SQL.Services
{
    public interface IBookingRepository
    {
        Task<IEnumerable<data_Booking>> GetBookingByDateRangeAsync(
           int businessId,
           int serviceId,
           DateTime startDate,
           DateTime endDate);

        Task<IEnumerable<data_Booking>> GetCustomerBookingsAsync(int customerId);

        Task<int> CancelOldBookingsAsync(int daysOld);
        Task UpdateStatusAsync(int bookingId, string newStatus);
        
    }
}
