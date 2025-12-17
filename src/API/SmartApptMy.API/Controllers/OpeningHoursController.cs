using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
//using Data.SmartApptMy.SQL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class OpeningHoursController : ControllerBase
    {
        private readonly IOpeningHoursService _openingHoursService;

        public OpeningHoursController(IOpeningHoursService openingHoursService)
        {
            _openingHoursService = openingHoursService;
        }

        [HttpGet("GetAll/{businessId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_OpeningHours>>>> GetAll(int businessId)
        {
            if (businessId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<business_OpeningHours>>.ValidationError
                    ("Invalid businessId."));
            }

            var response = await _openingHoursService.GetAllAsync(businessId);

            return StatusCode(response.StatusCode, response);
        }

        

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<business_OpeningHours>>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<business_OpeningHours>.ValidationError("Invalid opening hours Id."));
            }

            var response = await _openingHoursService.GetByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> Create([FromBody]business_OpeningHours openingHours)
        {
            if (openingHours == null)
            {
                return BadRequest(ApiResponse<int>.ValidationError("Opening hours data is required."));
            }

            var response = await _openingHoursService.CreateAsync(openingHours);

            if (response.Success && response.Data > 0)
            {
                return StatusCode(201, response);
            }

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<business_OpeningHours>>> Update(int id, [FromBody]business_OpeningHours openingHours)
        {
            if (openingHours == null)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Opening hours data is required."));
            }

            if (id != openingHours.OpeningHoursId)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Id in URL does not match Id in body."));
            }

            var response = await _openingHoursService.UpdateAsync(openingHours);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid opening hours Id."));
            }

            var response = await _openingHoursService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetByDay/{businessId}/{dayOfWeek}")]
        public async Task<ActionResult<ApiResponse<business_OpeningHours>>> GetByDay(int businessId, byte dayOfWeek)
        {
            if (businessId <= 0)
            {
                return BadRequest(ApiResponse<business_OpeningHours>.ValidationError("Invalid businessId."));
            }

            if (dayOfWeek < 1 || dayOfWeek > 7)
            {
                return BadRequest(ApiResponse<business_OpeningHours>.ValidationError("DayOfWeek must be between 1 and 7."));
            }

            var response = await _openingHoursService.GetByBusinessAndDayAsync(businessId, dayOfWeek);
            return StatusCode(response.StatusCode, response);
        }
    }
}
