
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using BusinessLogic.SmartApptMy.Services;
using BusinessLogic.SmartApptMy.Models;


namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api[Controller]")]
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessService _businessService;
       

        public BusinessController(IBusinessService businessService)
        {
            _businessService = businessService;
            
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_BusinessEntity>>>> GetAll()
        {
            var businesses = await _businessService.GetAllAsync();

            return StatusCode(businesses.StatusCode, businesses);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<business_BusinessEntity>>> GetById(int id)
        {
            var business = await _businessService.GetByIdAsync(id);

            return StatusCode(business.StatusCode, business);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> Create(business_BusinessEntity business)
        {
            var id = await _businessService.CreateAsync(business);

            return StatusCode(id.StatusCode, id);

        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<business_BusinessEntity>>> Update(int id, [FromBody] business_BusinessEntity business)
        {
            if (business == null)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Business data is required."));
            }

            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid business Id."));
            }

            ApiResponse<business_BusinessEntity> response = await _businessService.UpdateAsync(business);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid business Id."));
            }
            ApiResponse<bool> response = await _businessService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }

    }
}
