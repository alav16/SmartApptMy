using Azure;
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
using Microsoft.AspNetCore.Mvc;

namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class HolidayController : ControllerBase
    {
        private readonly IHolidayService _holidayService;

        public HolidayController(IHolidayService holidayService)
        {
            _holidayService = holidayService;
        }

        [HttpGet("GetAll/{businessId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_Holiday>>>> GetAll(int businessId)
        {
            if (businessId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<business_Holiday>>.ValidationError("Invalid businessId."));
            }
            ApiResponse<IEnumerable<business_Holiday>> holidays = await _holidayService.GetAllAsync(businessId);

            return StatusCode(holidays.StatusCode, holidays);
            //return Ok(ApiResponse<IEnumerable<business_Holiday>>.SuccessResponse(holidays, "Holidays retrieved successfully."));
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<business_Holiday>>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<business_Holiday>.ValidationError("Invalid holiday Id."));
            }
            ApiResponse<business_Holiday?> holiday = await _holidayService.GetByIdAsync(id);


            return StatusCode(holiday.StatusCode, holiday);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> Create(business_Holiday holiday)
        {

            if (holiday == null)
            {
                return BadRequest(ApiResponse<int>.ValidationError("Holiday data is required."));
            }

            ApiResponse<int> id = await _holidayService.CreateAsync(holiday);
            return StatusCode(id.StatusCode, id);
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<business_Holiday>>> Update(int id, [FromBody]business_Holiday holiday)
        {

            if (holiday == null)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Holiday data is required."));
            }

            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid holiday Id."));
            }

            if (id != holiday.HolidayId)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Id in URL does not match Id in body."));
            }

            var response = await _holidayService.UpdateAsync(holiday);

            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid holiday Id."));
            }

            ApiResponse<bool> response = await _holidayService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }
    }
}
