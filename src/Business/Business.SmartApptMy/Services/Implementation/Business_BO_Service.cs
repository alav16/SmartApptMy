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
    public class Business_BO_Service : IBusinessService
    {
        protected readonly IBusinessRepository _businessRepository;
        protected readonly ILoggerService<Business_BO_Service> _logger;
        public Business_BO_Service(IBusinessRepository businessRepository, ILoggerService<Business_BO_Service> loggerService)
        {
            _businessRepository = businessRepository;
            _logger = loggerService;
        }

        public virtual async Task<ApiResponse<IEnumerable<business_BusinessEntity>>> GetAllAsync()
        {
            _logger.LogInfo("Businesses begin loading");
            try
            {

                IEnumerable<data_BusinessEntity> businesses = await _businessRepository.GetAllAsync();

                IEnumerable<business_BusinessEntity> res = businesses.Select(RevMap);

                _logger.LogInfo("Businesses have been loaded");

                return ApiResponse<IEnumerable<business_BusinessEntity>>.SuccessResponse(res, "Busineses retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error accurred while loading businesses", ex);
                return ApiResponse<IEnumerable<business_BusinessEntity>>.ErrorResponse("Failed to load businesses", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_BusinessEntity?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<business_BusinessEntity?>.ValidationError("Invalid ID");
                }
                data_BusinessEntity? business = await _businessRepository.GetByIdAsync(id);

                if (business == null)
                {
                    _logger.LogWarning("Business has not found");
                    return ApiResponse<business_BusinessEntity?>.NotFound("Business not found");
                }

                business_BusinessEntity businessBusiness = RevMap(business);
                _logger.LogInfo("Business has found");
                return ApiResponse<business_BusinessEntity?>.SuccessResponse(businessBusiness);
                
            }
            catch(Exception ex)
            {
                _logger.LogError("Error loading business", ex);
                return ApiResponse<business_BusinessEntity?>.ErrorResponse("Failed to load business", ex.Message); ;
            }
        }

        public virtual async Task<ApiResponse<int>> CreateAsync(business_BusinessEntity business_BusinessEntity)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(business_BusinessEntity.Name))
                {
                    return ApiResponse<int>.ValidationError("Business name is required");
                }

                if (string.IsNullOrWhiteSpace(business_BusinessEntity.TimeZone))
                {
                    business_BusinessEntity.TimeZone = "Asia/Yerevan";
                }


                data_BusinessEntity businessEntity = MapperData(business_BusinessEntity);
                
                int id = await _businessRepository.CreateAsync(businessEntity);

                _logger.LogInfo("Business has been created");
                return ApiResponse<int>.SuccessResponse(id, "Business created");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error creating business", ex);
                return ApiResponse<int>.ErrorResponse("Failed to create business", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_BusinessEntity>> UpdateAsync(business_BusinessEntity business_BusinessEntity)
        {
            try
            {
                if (business_BusinessEntity.BusinessId <= 0)
                {
                    return ApiResponse<business_BusinessEntity>.ValidationError("BusinessId is required");
                }
                if (string.IsNullOrWhiteSpace(business_BusinessEntity.Name))
                {
                    return ApiResponse<business_BusinessEntity>.ValidationError("Business name is required");
                }

                if (string.IsNullOrWhiteSpace(business_BusinessEntity.TimeZone))
                {
                    business_BusinessEntity.TimeZone = "Asia/Yerevan";
                }

                data_BusinessEntity businessEntity = MapperData(business_BusinessEntity);
                var updatedBusiness = await _businessRepository.UpdateAsync(businessEntity);

                if (updatedBusiness == null)
                {
                    _logger.LogWarning("Business not found for update");
                    return ApiResponse<business_BusinessEntity>.NotFound("Business not found for update");
                }

                var updateBusiness = RevMap(updatedBusiness);

                _logger.LogInfo("Business has been updated");

                return ApiResponse<business_BusinessEntity>.SuccessResponse(updateBusiness, "Business updated successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error updated business", ex);
                return ApiResponse<business_BusinessEntity>.ErrorResponse("Failed to updated business", ex.Message);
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
                bool deleted = await _businessRepository.DeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("Business not found for deletion");
                    return ApiResponse<bool>.NotFound("Business not found");
                }
                _logger.LogInfo("Business has been deleted");
                return ApiResponse<bool>.SuccessResponse(true, "Business deleted successfully");
            }
            catch(Exception ex) 
            {
                _logger.LogError("Error deleting business", ex);
                return ApiResponse<bool>.ErrorResponse("Failed to delete business", ex.Message);
            }
        }

        private static data_BusinessEntity MapperData(business_BusinessEntity business) //business data
        {
            return new data_BusinessEntity
            {
                BusinessId = business.BusinessId,
                Name = business.Name,
                Email = business.Email,
                Phone = business.Phone,

                TimeZone = business.TimeZone,
                SettingsJson = business.SettingsJson
                
            };
        }

        private static business_BusinessEntity RevMap(data_BusinessEntity businessEntity) //data business
        {
            return new business_BusinessEntity
            {
                BusinessId = businessEntity.BusinessId,
                Name = businessEntity.Name,
                Email = businessEntity.Email,
                Phone = businessEntity.Phone,

                TimeZone = businessEntity.TimeZone,
                SettingsJson = businessEntity.SettingsJson,
                CreatedAtUtc = businessEntity.CreatedAtUtc,
            };
        }
    }
}

