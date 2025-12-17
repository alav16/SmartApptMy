using Azure;
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
using Microsoft.AspNetCore.Mvc;

namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;
       

        public ClientController(IClientService bookingService)
        {
            _clientService = bookingService;
        }

        [HttpGet("GetAvailableHours/{businessId}/services/{serviceId}/available-hours")]

        public async Task<ActionResult<IEnumerable<business_AvailableSlot>>> GetAvailableHours(
            int businessId, int serviceId, [FromQuery] DateOnly date)
        {

            var result = await _clientService.GetAvailableHoursAsync(businessId, serviceId, date);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCalendarMonthly/{businessId}/{year}/{month}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_CalendarMonthly>>>> GetCalendarMonthly(
           int businessId, int year, int month)
        {
            var res = await _clientService.GetCalendarMonthlyAsync(businessId, year, month);
            return StatusCode(res.StatusCode, res);
        }

        [HttpGet("GetByDateRange/{businessId}/{startDate}/{endDate}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_Booking>>>> GetBookingByDateRangeAsync(
               int businessId,
               int serviceId,
               DateTime startDate,
               DateTime endDate)
        {
            var bookings = await _clientService.GetBookingByDateRangeAsync(businessId, serviceId, startDate, endDate);

            return StatusCode(bookings.StatusCode, bookings );
        }

        [HttpGet("GetCustomerBookings/{customerId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_Booking>>>> GetCustomerBookingsAsync(int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<business_Booking>>.ValidationError("Invalid customerId."));
            }

            ApiResponse<IEnumerable<business_Booking>> bookings = await _clientService.GetCustomerBookingsAsync(customerId);

            return StatusCode(bookings.StatusCode, bookings);
        }

        [HttpDelete("CancelOldBookings/{daysOld}")]
        public async Task<ActionResult<ApiResponse<int>>> CancelOldBookingsAsync(int daysOld)
        {
            if (daysOld <= 0)
            {
                return BadRequest(ApiResponse<int>.ValidationError("daysOld must be greater than 0."));
            }
                
            var deletedCount = await _clientService.CancelOldBookingsAsync(daysOld);
            return StatusCode(deletedCount.StatusCode, deletedCount);
        }

        [HttpPatch("UpdateStatus{bookingId}")]
        public async Task<ActionResult> UpdateStatusAsync(int bookingId, [FromQuery] string newStatus)
        {
            if (bookingId <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid bookingId."));
            }   

            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return BadRequest(ApiResponse<object>.ValidationError("Status cannot be empty."));
            }
            await _clientService.UpdateStatusAsync(bookingId, newStatus);
            //return Ok();
            return Ok(ApiResponse<object?>.SuccessResponse(null, "Status updated successfully"));
        }
    }
}
