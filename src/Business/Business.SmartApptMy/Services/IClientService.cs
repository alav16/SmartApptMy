using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;

namespace BusinessLogic.SmartApptMy.Services
{
    public interface IClientService
    {
        Task<ApiResponse<IEnumerable<business_AvailableSlot>>> GetAvailableHoursAsync(
          int businessId, int serviceId, DateOnly date);

        Task<ApiResponse<IEnumerable<business_CalendarMonthly>>> GetCalendarMonthlyAsync
            (int businessId, int year, int month);

        Task<ApiResponse<IEnumerable<business_Booking>>> GetBookingByDateRangeAsync(
           int businessId,
           int serviceId,
           DateTime startDate,
           DateTime endDate);

        Task<ApiResponse<IEnumerable<business_Booking>>> GetCustomerBookingsAsync(int customerId);

        Task<ApiResponse<int>> CancelOldBookingsAsync(int daysOld);
        Task UpdateStatusAsync(int bookingId, string newStatus);
        
    }
}
