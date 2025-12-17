using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
using Common.Logging;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessLogic.SmartApptMy.Services.Implementation
{
    public class OpeningHours_BO_Service : IOpeningHoursService
    {
        protected readonly IOpeningHoursRepository _openingHoursRepository;
        protected readonly ILoggerService<OpeningHours_BO_Service> _logger;
        public OpeningHours_BO_Service(IOpeningHoursRepository openingHoursrepository, ILoggerService<OpeningHours_BO_Service> logger)
        {
            _openingHoursRepository = openingHoursrepository;
            _logger = logger;
        }

        public virtual async Task<ApiResponse<IEnumerable<business_OpeningHours>>> GetAllAsync(int businessId)
        {
            try
            {
                IEnumerable<data_OpeningHours> openingHours = await _openingHoursRepository.GetAllAsync(businessId);

                IEnumerable<business_OpeningHours> res = openingHours.Select(RevMap);

                _logger.LogWarning("Openinghours have been loaded");

                return ApiResponse<IEnumerable<business_OpeningHours>>.SuccessResponse(res, "Opening Hours retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error accurred while opening hours", ex);
                return ApiResponse<IEnumerable<business_OpeningHours>>.ErrorResponse("Failed to load opening hours", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_OpeningHours?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<business_OpeningHours?>.ValidationError("Invalid Id");
                }
                data_OpeningHours? openingHour = await _openingHoursRepository.GetByIdAsync(id);

                if(openingHour == null)
                {
                    _logger.LogInfo("Working hour has not found");
                    return ApiResponse<business_OpeningHours?>.NotFound("Opening hour not found");
                }

                var businessOpeningHour = RevMap(openingHour);
                _logger.LogInfo("Opening Hour has found");
                return ApiResponse<business_OpeningHours?>.SuccessResponse(businessOpeningHour);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading opening hour", ex);
                return ApiResponse<business_OpeningHours?>.ErrorResponse("Failed to load opening hour", ex.Message);

            }
        }   

        public virtual async Task<ApiResponse<int>> CreateAsync(business_OpeningHours business_OpeningHours)
        {
            try
            {
                if (business_OpeningHours.BusinessId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid BusinessId");
                }

                if (business_OpeningHours.DayOfWeek < 1 || business_OpeningHours.DayOfWeek > 7)
                {
                    return ApiResponse<int>.ValidationError("DayOfWeek must be between 1-7");
                }

                data_OpeningHours openingHours = Mapper(business_OpeningHours);
                var id = await _openingHoursRepository.CreateAsync(openingHours);

                _logger.LogInfo("Opening Hour has been created");
                return ApiResponse<int>.SuccessResponse(id, "Opening hour has been created");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error creating opening hour", ex);
                return ApiResponse<int>.ErrorResponse("Failed to create opening hour", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_OpeningHours>> UpdateAsync(business_OpeningHours business_OpeningHours)
        {
            try
            {
                if (business_OpeningHours.OpeningHoursId <= 0)
                {
                    return ApiResponse<business_OpeningHours>.ValidationError("OpenigHoursId is reuired");
                }

                data_OpeningHours openingHours = Mapper(business_OpeningHours);

                var updated = await _openingHoursRepository.UpdateAsync(openingHours);

                if (updated == null)
                {
                    _logger.LogWarning("Opening hour not found for update");
                    return ApiResponse<business_OpeningHours>.NotFound("Opening hour not found for update");
                }

                var updatedBusiness = RevMap(updated);
                _logger.LogInfo("Opening hour has been updated");
                return ApiResponse<business_OpeningHours>.SuccessResponse(updatedBusiness, "Opening Hour updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error updated opening hour", ex);
                return ApiResponse<business_OpeningHours>.ErrorResponse("Failed to updated opening hour", ex.Message);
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

                bool deleted = await _openingHoursRepository.DeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("Opening hour not found for deleteion");
                    return ApiResponse<bool>.NotFound("Opening hour not found");
                }
                _logger.LogInfo("Opening hour has been deleted");
                return ApiResponse<bool>.SuccessResponse(true, "Opening hour deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error deleting opening hour", ex);
                return ApiResponse<bool>.ErrorResponse("Failed to delete opening hour", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_OpeningHours?>> GetByBusinessAndDayAsync(int businessid, byte dayOfWeek)
        {
            try
            {
                if (businessid <= 0)
                {
                    return ApiResponse<business_OpeningHours?>.ValidationError("Invalid ID");
                }


                if (dayOfWeek < 1 || dayOfWeek > 7)
                {
                    return ApiResponse<business_OpeningHours?>.ValidationError("DayOfWeek must be between 1-7");
                }
                data_OpeningHours opening = await _openingHoursRepository.GetByBusinessAndDayAsync(businessid, dayOfWeek);
                
                
                if (opening == null)
                {
                    _logger.LogInfo("There is no Opening Hour");
                    return ApiResponse<business_OpeningHours?>.NotFound("Opening hour not found");
                }


                business_OpeningHours businessOpeningHour = RevMap(opening);
                _logger.LogInfo("Opening hour has found");
                return ApiResponse<business_OpeningHours?>.SuccessResponse(businessOpeningHour);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error", ex);
                return ApiResponse<business_OpeningHours?>.ErrorResponse("Failed to load opening hour", ex.Message);
            }
        }

        private static data_OpeningHours Mapper(business_OpeningHours business_OpeningHours)
            //business -> data
        {
            return new data_OpeningHours
            {
                OpeningHoursId = business_OpeningHours.OpeningHoursId,
                BusinessId = business_OpeningHours.BusinessId,
                DayOfWeek = business_OpeningHours.DayOfWeek,
                OpenTime = TimeSpan.Parse(business_OpeningHours.OpenTime),
                CloseTime =TimeSpan.Parse(business_OpeningHours.CloseTime)
            };
        }

        private static business_OpeningHours RevMap(data_OpeningHours data_OpeningHours)
        {
            return new business_OpeningHours
            {
                OpeningHoursId = data_OpeningHours.OpeningHoursId,
                BusinessId = data_OpeningHours.BusinessId,
                DayOfWeek = data_OpeningHours.DayOfWeek,
                OpenTime = data_OpeningHours.OpenTime.ToString(@"hh\:mm"),
                CloseTime = data_OpeningHours.CloseTime.ToString(@"hh\:mm")
            };
        }
    }
}
