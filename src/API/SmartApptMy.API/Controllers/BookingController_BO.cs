using Azure;
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
using Microsoft.AspNetCore.Mvc;


namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BookingController_BO : ControllerBase
    {
        private readonly IBookingService_BO _bookingService;
       

        public BookingController_BO(IBookingService_BO bookingService)
        {
            _bookingService = bookingService;
           
        }

        [HttpGet("GetAll/{businessId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_Booking>>>> GetAll(int businessId)
        {
            if (businessId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<business_Booking>>.ValidationError("Invalid businessId."));
            }
            var bookings = await _bookingService.GetAllAsync(businessId);

            return StatusCode(bookings.StatusCode, bookings);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<business_Booking>>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<business_Booking>.ValidationError("Invalid booking Id."));
            }
               
            var booking = await _bookingService.GetByIdAsync(id);
            
           
            return StatusCode(booking.StatusCode, booking);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] business_Booking booking)
        {
            if (booking == null)
            {
                return BadRequest(ApiResponse<int>.ValidationError("Booking data is required."));
            }

            var id = await _bookingService.CreateAsync(booking);
            return StatusCode(id.StatusCode, id);
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<business_Booking>>> Update(int id, [FromBody] business_Booking booking)
        {
            if (booking == null)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Booking data is required."));
            }
                
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid booking Id."));
            }
                
            if (id != booking.BookingId)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Id in URL does not match Id in body."));
            }

            ApiResponse<business_Booking> response = await _bookingService.UpdateAsync(booking);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid booking Id."));
            }
                
            var response = await _bookingService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }

    }
}
