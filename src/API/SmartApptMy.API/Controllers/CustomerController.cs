
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;

using Microsoft.AspNetCore.Mvc;

namespace SmartApptMy.API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
  

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
            
        }

        [HttpGet("GetAll/{businessId}")]
        public async  Task<ActionResult<ApiResponse<IEnumerable<business_Customer>>>> GetAll(int businessId)
        {
            if (businessId <= 0)
            {
                return BadRequest(ApiResponse<IEnumerable<business_Booking>>.ValidationError("Invalid businessId."));
            }
            var customers = await _customerService.GetAllAsync(businessId);

            return StatusCode(customers.StatusCode, customers);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<business_Customer>>> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<business_Customer>.ValidationError("Invalid customer Id."));
            }

            ApiResponse<business_Customer?> customer = await _customerService.GetByIdAsync(id);

            return StatusCode(customer.StatusCode, customer);
        }

        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> Create(business_Customer customer)
        {
            if (customer == null)
            {
                return BadRequest(ApiResponse<int>.ValidationError("Booking data is required."));
            }

            var id = await _customerService.CreateAsync(customer);
            return StatusCode(id.StatusCode, id);
        }

        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<business_Customer>>> Update(int id, [FromBody]business_Customer customer)
        {
            if (customer == null)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Customer data is required."));
            }

            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid customer Id."));
            }

            if (id != customer.CustomerId)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Id in URL does not match Id in body."));
            }
                    
            var response = await _customerService.UpdateAsync(customer);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("Delete/{id}")]
        public async  Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<object>.ValidationError("Invalid customer Id."));
            }
            ApiResponse<bool> response = await _customerService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }
    }
}
