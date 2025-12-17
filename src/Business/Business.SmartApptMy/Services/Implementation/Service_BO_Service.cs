using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
using Common.Logging;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;
using Microsoft.IdentityModel.Tokens;

namespace Business.SmartApptMy.Services.Implementation
{
    public class Service_BO_Service : IServiceService
    {
        protected readonly IServiceRepository _serviceRepository;
        protected readonly ILoggerService<Service_BO_Service> _logger;

        public Service_BO_Service(IServiceRepository serviceRepository, ILoggerService<Service_BO_Service> logger)
        {
            _serviceRepository = serviceRepository;
            _logger = logger;
        }

        public virtual async Task<ApiResponse<IEnumerable<business_ServiceEntity>>> GetAllAsync(int businessId)
        {
            try
            {
                IEnumerable<data_ServiceEntity> services = await _serviceRepository.GetAllAsync(businessId);

                IEnumerable<business_ServiceEntity> res = services.Select(RevMap);

                _logger.LogInfo("Services have been loaded");

                return ApiResponse<IEnumerable<business_ServiceEntity>>.SuccessResponse(res, "Services retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error accurred while loading services", ex);
                return ApiResponse<IEnumerable<business_ServiceEntity>>.ErrorResponse("Failed to load services", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_ServiceEntity?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<business_ServiceEntity?>.ValidationError("Invalid ID");
                }

                data_ServiceEntity? service = await _serviceRepository.GetByIdAsync(id);
                
                if (service == null)
                {
                    _logger.LogWarning("Service has not found");
                    return ApiResponse<business_ServiceEntity?>.NotFound("Service not found");
                }

                business_ServiceEntity businessService = RevMap(service);
                _logger.LogInfo("Service has been found");
                return ApiResponse<business_ServiceEntity?>.SuccessResponse(businessService);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error loading service", ex);
                return ApiResponse<business_ServiceEntity?>.ErrorResponse("Failed to load service", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<int>> CreateAsync(business_ServiceEntity serviceModel)
        {
            try
            {
                if (serviceModel.BusinessId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid BusinessId");
                }

                if (string.IsNullOrWhiteSpace(serviceModel.Name))
                {
                    return ApiResponse<int>.ValidationError("Name is required");
                }

                if (serviceModel.DurationMin <= 0)
                {
                    return ApiResponse<int>.ValidationError("Duration is required and must be possitive");
                }

                if (serviceModel.Price <= 0)
                {
                    return ApiResponse<int>.ValidationError("Price is required and must be bpssitive");
                }

                data_ServiceEntity service = Mapper(serviceModel);

                int id = await _serviceRepository.CreateAsync(service);

                _logger.LogInfo("Service created");
                return ApiResponse<int>.SuccessResponse(id, "Service created");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error creating service", ex);
                return ApiResponse<int>.ErrorResponse("Failed to create service", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_ServiceEntity>> UpdateAsync(business_ServiceEntity serviceModel)
        {
            try
            {
                if (serviceModel.ServiceId <= 0)
                {
                    return ApiResponse<business_ServiceEntity>.ValidationError("Id is reuired");
                }

                if (string.IsNullOrWhiteSpace(serviceModel.Name))
                {
                    return ApiResponse<business_ServiceEntity>.ValidationError("Service name is required");
                }

                data_ServiceEntity service = Mapper(serviceModel);
                data_ServiceEntity updated = await _serviceRepository.UpdateAsync(service);

                if (updated == null)
                {
                    _logger.LogWarning("Service not found for update");
                    return ApiResponse<business_ServiceEntity>.NotFound("Service not found for update");
                }

                business_ServiceEntity businessService = RevMap(updated);

                _logger.LogInfo($"Service is updated");

                return ApiResponse<business_ServiceEntity>.SuccessResponse(businessService, "Service updated successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error updated service", ex);
                return ApiResponse<business_ServiceEntity>.ErrorResponse("Failed to updated service", ex.Message);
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

                bool deleted = await _serviceRepository.DeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("Service not found for deleteion");
                    return ApiResponse<bool>.NotFound("Service not found");
                }
                _logger.LogInfo("Service has been deleted");
                return ApiResponse<bool>.SuccessResponse(true, "Service deleted successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error deleting service", ex);
                return ApiResponse<bool>.ErrorResponse("Failed to delete service", ex.Message);
            }
        }

        private static data_ServiceEntity Mapper(business_ServiceEntity business_ServiceEntity)
        {
            return new data_ServiceEntity
            {
                ServiceId = business_ServiceEntity.ServiceId,
                BusinessId = business_ServiceEntity.BusinessId,
                Name = business_ServiceEntity.Name,
                DurationMin = business_ServiceEntity.DurationMin,
                Price = business_ServiceEntity.Price,
                IsActive = business_ServiceEntity.IsActive
            };
        }

        private static business_ServiceEntity RevMap(data_ServiceEntity data_ServiceEntity)
        {

            return new business_ServiceEntity
            {
                ServiceId = data_ServiceEntity.ServiceId,
                BusinessId = data_ServiceEntity.BusinessId,
                Name = data_ServiceEntity.Name,
                DurationMin = data_ServiceEntity.DurationMin,
                Price = data_ServiceEntity.Price,
                IsActive = data_ServiceEntity.IsActive
            };
        }
    }
}
