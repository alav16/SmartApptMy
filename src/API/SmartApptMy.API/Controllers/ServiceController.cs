
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
using Microsoft.AspNetCore.Mvc;


namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        

        public ServiceController(IServiceService serviceService)
        {
            _serviceService = serviceService;
            
        }

        [HttpGet("GetAll/{businessId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<business_ServiceEntity>>>> GetAll(int businessId)
        {
            if (businessId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<business_Booking>>.ValidationError("Invalid businessId."));
            }
            var services = await _serviceService.GetAllAsync(businessId);

            return StatusCode(services.StatusCode, services);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<business_ServiceEntity>>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<business_Customer>.ValidationError("Invalid service Id."));
            }

            ApiResponse<business_ServiceEntity?> servicec = await _serviceService.GetByIdAsync(id);

            return StatusCode(servicec.StatusCode, servicec);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> Create([FromBody]business_ServiceEntity service)
        {
            if (service == null)
            {
                return BadRequest(ApiResponse<int>.ValidationError("Service data is required."));
            }

            var id = await _serviceService.CreateAsync(service);
            return StatusCode(id.StatusCode, id);
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<business_ServiceEntity>>> Update(int id, [FromBody]business_ServiceEntity service)
        {
            if (service == null)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Service data is required."));
            }

            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid service Id."));
            }

            if (id != service.ServiceId)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Id in URL does not match Id in body."));
            }

            var response = await _serviceService.UpdateAsync(service);
            return StatusCode(response.StatusCode, response);
        }
            
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid service Id."));
            }
            ApiResponse<bool> response = await _serviceService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }
    }
}
    