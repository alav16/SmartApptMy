using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
using Common.Logging;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;
using Data.SmartApptMy.SQL.Services.RepositoryImplementtion;

namespace BusinessLogic.SmartApptMy.Services.Implementation
{
    public class Holiday_BO_Service : IHolidayService
    {
        protected readonly IHolidayRepository _holidayRepository;
        protected readonly ILoggerService<Holiday_BO_Service> _logger;
        public Holiday_BO_Service(IHolidayRepository holidayRepository, ILoggerService<Holiday_BO_Service> logger)
        {
            _holidayRepository = holidayRepository;
            _logger =  logger;
        }


        public virtual async Task<ApiResponse<IEnumerable<business_Holiday>>> GetAllAsync(int businessId)
        {
            try
            {
                IEnumerable<data_Holiday> holidays = await _holidayRepository.GetAllAsync(businessId);


                IEnumerable<business_Holiday> res = holidays.Select(RevMap);

                _logger.LogInfo("Holidays have been loaded");
                return ApiResponse<IEnumerable<business_Holiday>>.SuccessResponse(res, "Holidays retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error accurred while loading holidays", ex);
                return ApiResponse<IEnumerable<business_Holiday>>.ErrorResponse("Failed to load holidays", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_Holiday?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return ApiResponse<business_Holiday?>.ValidationError("Invalid ID");
                }

                data_Holiday? holiday = await _holidayRepository.GetByIdAsync(id);

                if (holiday == null)
                {
                    _logger.LogWarning("Holiday has not found");
                    return ApiResponse<business_Holiday?>.NotFound("Holiday not found");
                }

                business_Holiday businessHoliday = RevMap(holiday);
                _logger.LogInfo("Holiday has found");
                return ApiResponse<business_Holiday?>.SuccessResponse(businessHoliday);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error loading holiday", ex);
                return ApiResponse<business_Holiday?>.ErrorResponse("Failed to load holiday", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<int>> CreateAsync(business_Holiday holidayBusiness)
        {
            try
            {
                if (holidayBusiness.BusinessId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid BusinessId");
                }
                if (holidayBusiness.HolidayDate == default)
                {
                    return ApiResponse<int>.ValidationError("Holiday date is required");
                }

                data_Holiday holiday = Mapper(holidayBusiness);
                int id = await _holidayRepository.CreateAsync(holiday);

                _logger.LogInfo("Holiday has been created");
                return ApiResponse<int>.SuccessResponse(id, "Holiday created");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error creating holiday", ex);
                return ApiResponse<int>.ErrorResponse("Failed to create holiday", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_Holiday>> UpdateAsync(business_Holiday holidayBusiness)
        {
            try
            {
                if (holidayBusiness.HolidayId <= 0)
                {
                    return ApiResponse<business_Holiday>.ValidationError("HolidayIs is reuired");
                }

                data_Holiday holiday = Mapper(holidayBusiness);
                var updatedData = await _holidayRepository.UpdateAsync(holiday);

                if (updatedData == null)
                {
                    _logger.LogWarning("Holiday not found for update");
                    return ApiResponse<business_Holiday>.NotFound("Holiday not found for update");
                }

                var updatedHoliday = RevMap(updatedData);

                _logger.LogInfo("Holiday has been updated");
                return ApiResponse<business_Holiday>.SuccessResponse(updatedHoliday, "Holiday updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error updated holiday", ex);
                return ApiResponse<business_Holiday>.ErrorResponse("Failed to updated holiday", ex.Message);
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

                bool deleted = await _holidayRepository.DeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("Holiday not found for deleteion");
                    return ApiResponse<bool>.NotFound("Holiday not found");
                }

                _logger.LogInfo("Holiday deleted");
                return ApiResponse<bool>.SuccessResponse(true, "Holiday deleted successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error deleting holiday", ex);
                return ApiResponse<bool>.ErrorResponse("Failed to delete holiday", ex.Message);
            }
        }

   
        public virtual async Task<ApiResponse<IEnumerable<business_Holiday>>> GetHolidaysByDateRangeAsync
            (int businessId, DateOnly startDate, DateOnly endDate)
        {
            try
            {
                if (businessId <= 0)
                {
                    return ApiResponse<IEnumerable<business_Holiday>>.ValidationError("Invalid ID");
                }

                if (startDate > endDate)
                {
                    return ApiResponse<IEnumerable<business_Holiday>>.ValidationError("StartDate can not be greater than endDate");
                }

                if (startDate.Year < 1900 || endDate.Year > 2050)
                {
                    return ApiResponse<IEnumerable<business_Holiday>>.ValidationError("Invalid date range");
                }

                IEnumerable<data_Holiday> holidays = await _holidayRepository.GetHolidaysByDateRangeAsync(businessId, startDate, endDate);

                var businessHolidays = holidays.Select(RevMap);

                return ApiResponse<IEnumerable<business_Holiday>>.SuccessResponse(businessHolidays, "Holidays retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error fetching holidays for BusinessId", ex);
                return ApiResponse<IEnumerable<business_Holiday>>.ErrorResponse("Failed to retrieve holidays", ex.Message);
            }
        }

        private static data_Holiday Mapper(business_Holiday holiday)//business -> data
        {
            return new data_Holiday
            {

                HolidayId = holiday.HolidayId,
                BusinessId = holiday.BusinessId,
                HolidayDate = holiday.HolidayDate,
                Reason = holiday.Reason
            };
        }

        private static business_Holiday RevMap(data_Holiday holiday)//data -> business
        {
            return new business_Holiday
            {
                HolidayId = holiday.HolidayId,
                BusinessId = holiday.BusinessId,
                HolidayDate = holiday.HolidayDate,
                Reason = holiday.Reason
            };
        }
    }
}
