using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
using Common.Logging;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;

namespace BusinessLogic.SmartApptMy.Services.Implementation
{
    public class Customer_BO_Service : ICustomerService
    {
        protected readonly ICustomerRepository _customerRepository;
        protected readonly ILoggerService<Customer_BO_Service> _logger;

        public Customer_BO_Service(ICustomerRepository customerRepository, ILoggerService<Customer_BO_Service> logger)
        {
            _customerRepository = customerRepository;
            _logger = logger;
        }

        public virtual async Task<ApiResponse<IEnumerable<business_Customer>>> GetAllAsync(int businessId)
        {
            try
            {
                IEnumerable<data_Customer> customers = await _customerRepository.GetAllAsync(businessId);

                IEnumerable<business_Customer> res = customers.Select(RevMap);
                _logger.LogInfo("Clients has been loaded");

                return ApiResponse<IEnumerable<business_Customer>>.SuccessResponse(res, "Customers retrieved successfully"); 
            }
            catch (Exception ex)
            {
                _logger.LogError("Error accurred while loading customers", ex);
                return ApiResponse<IEnumerable<business_Customer>>.ErrorResponse("Failed to load business", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_Customer?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<business_Customer?>.ValidationError("Invalid ID");
                }

                data_Customer? customer = await _customerRepository.GetByIdAsync(id);
                if (customer == null)
                {
                    _logger.LogWarning("Customer has not found");
                    return ApiResponse<business_Customer?>.NotFound("Customer not found");
                }

                var businessCustomer = RevMap(customer);
                _logger.LogInfo("Client has found");
                return ApiResponse<business_Customer?>.SuccessResponse(businessCustomer);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error loading customer", ex);
                return ApiResponse<business_Customer?>.ErrorResponse("Failed to load customer", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<int>> CreateAsync(business_Customer customerBusiness)
        {
            
            try
            {
                if (customerBusiness.BusinessId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid Id");
                }

                if (string.IsNullOrWhiteSpace(customerBusiness.FullName))
                {
                    return ApiResponse<int>.ValidationError("FullName is required");
                }

                data_Customer customer = Mapper(customerBusiness);

                int id = await _customerRepository.CreateAsync(customer);

                _logger.LogInfo("Client has been created");
                return ApiResponse<int>.SuccessResponse(id, "Customer has been created");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error creating customer", ex);
                return ApiResponse<int>.ErrorResponse("Failed to create customer", ex.Message);
            }

        }

        public virtual async Task<ApiResponse<business_Customer>> UpdateAsync(business_Customer customerBusiness)
        {
            try
            {
                if (customerBusiness.CustomerId <= 0)
                {
                    return ApiResponse<business_Customer>.ValidationError("Id is required");
                }

                if (string.IsNullOrWhiteSpace(customerBusiness.FullName))
                {
                    return ApiResponse<business_Customer>.ValidationError("FullName is required");
                }

                data_Customer customer = Mapper(customerBusiness);
                var updatedData = await _customerRepository.UpdateAsync(customer);

                if (updatedData == null)
                {
                    _logger.LogWarning("Customer not found for update");
                    return ApiResponse<business_Customer>.NotFound("Customer not found for update");
                }

                var updateCustomer = RevMap(updatedData);

                _logger.LogInfo("Customer has been updated");
                return ApiResponse<business_Customer>.SuccessResponse(updateCustomer, "Customer updated successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error updated customer", ex);
                return ApiResponse<business_Customer>.ErrorResponse("Failed to updated customer", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<bool>.ValidationError("Invalid ID");
                }

                bool deleted = await _customerRepository.DeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("Customer not found for deleteion");
                    return ApiResponse<bool>.NotFound("Customer not found");
                }
                
                _logger.LogInfo("Client has been deleted");
                return ApiResponse<bool>.SuccessResponse(true, "Customer deleted successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error deleting customer", ex);
                return ApiResponse<bool>.ErrorResponse("Failed to delete customer", ex.Message);
            }
        }

        private static data_Customer Mapper(business_Customer customerBusiness) //business -> data
        {
            return new data_Customer
            {
                CustomerId = customerBusiness.CustomerId,
                BusinessId = customerBusiness.BusinessId,
                FullName = customerBusiness.FullName,
                Email = customerBusiness.Email,
                Phone = customerBusiness.Phone
            };
        }

        private static business_Customer RevMap(data_Customer customer)
        {
            return new business_Customer
            {
                CustomerId = customer.CustomerId,
                BusinessId = customer.BusinessId,
                FullName = customer.FullName,
                Email = customer.Email,
                Phone = customer.Phone,
                CreatedAtUtc = customer.CreatedAtUtc,
            };
        }
    }
}
