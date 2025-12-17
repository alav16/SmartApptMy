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
    public class Booking_BO_Service : IBookingService_BO
    {
        private readonly IBookingRepository_BO _bookingRepositoryBO;
        private readonly ILoggerService<Booking_BO_Service> _logger;

        public Booking_BO_Service(IBookingRepository_BO bookingRepositoryBO, ILoggerService<Booking_BO_Service> logger)
        {
            _bookingRepositoryBO = bookingRepositoryBO;
            _logger = logger;
        }

        public virtual async Task<ApiResponse<IEnumerable<business_Booking>>> GetAllAsync(int businessId)
        {
            _logger.LogInfo("Loading all bookings");
            try
            {
                IEnumerable<data_Booking> bookings = await _bookingRepositoryBO.GetAllAsync(businessId);

                if (bookings == null || !bookings.Any())
                {
                    _logger.LogWarning("Bookings have not found");
                    return ApiResponse<IEnumerable<business_Booking>>.NotFound("Booking has not found");
                }

                IEnumerable<business_Booking> res =  bookings.Select(RevMap);

                _logger.LogInfo("Bookings are loading ");
                return ApiResponse<IEnumerable<business_Booking>>.SuccessResponse(res, "bookings have been loaded");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error accurred while loading bookings", ex);
                return ApiResponse<IEnumerable<business_Booking>>.ErrorResponse("Failed to load bookings", ex.Message);            
            }
        }

        public virtual async Task<ApiResponse<business_Booking?>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid id");
                    return ApiResponse<business_Booking?>.ValidationError("Invalid id");
                }

                data_Booking? booking = await _bookingRepositoryBO.GetByIdAsync(id);
                if (booking == null)
                {
                    _logger.LogWarning("Booking has not found");
                    return ApiResponse<business_Booking?>.NotFound("Booking not found");
                }

                var businessBooking = RevMap(booking);
                _logger.LogInfo("Booking has found");
                return ApiResponse<business_Booking?>.SuccessResponse(businessBooking);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error loading booking", ex);
                return ApiResponse<business_Booking?>.ErrorResponse("Failed to load booking", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<int>> CreateAsync(business_Booking business_Booking)
        {
            try
            {
                if (business_Booking.BusinessId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid businessId");
                }
                if (business_Booking.ServiceId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid serviceId");
                }
                if (business_Booking.CustomerId <= 0)
                {
                    return ApiResponse<int>.ValidationError("Invalid customerId");
                }
                if (business_Booking.EndAtUtc <= business_Booking.StartAtUtc)
                {
                    return ApiResponse<int>.ValidationError("End time must be greater");
                }

                if (string.IsNullOrWhiteSpace(business_Booking.Status))
                {
                    business_Booking.Status = "Pending";
                }

                data_Booking booking = MapperData(business_Booking);
                int id = await _bookingRepositoryBO.CreateAsync(booking);

                _logger.LogInfo("Booking has created");
                return ApiResponse<int>.SuccessResponse(id, "Booking has created");
            }
            catch(Exception ex)
            {
                _logger.LogError("Booking has not created");
                return ApiResponse<int>.ErrorResponse("Booking has not created", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<business_Booking>> UpdateAsync(business_Booking business_Booking)
        {
            try
            {
                if (business_Booking.BookingId <= 0)
                {
                    _logger.LogWarning("Invalid Booking Id");
                    return ApiResponse<business_Booking>.ValidationError("Booking Id is required");
                }

                if (business_Booking.EndAtUtc <= business_Booking.StartAtUtc)
                {
                    return ApiResponse<business_Booking>.ValidationError("End time must be greater");
                }

                data_Booking book = MapperData(business_Booking);   
                await _bookingRepositoryBO.UpdateAsync(book);

                var updateBusinessBooking = RevMap(book);
                _logger.LogInfo("Booking updated");

                return ApiResponse<business_Booking>.SuccessResponse(updateBusinessBooking, "booking ha been updated");
            }
            catch(Exception ex)
            {
                _logger.LogError($"Booking has not updated:", ex);
                return ApiResponse<business_Booking>.ErrorResponse("Failed to updated booking", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid id");
                   return ApiResponse<bool>.ValidationError("Invalid id");
                }

                bool deleted = await _bookingRepositoryBO.DeleteAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("Booking not found for deleteion");
                    return ApiResponse<bool>.NotFound("Booking not found");
                }
                _logger.LogInfo("Booking has been deleted");

                return ApiResponse<bool>.SuccessResponse(true, "Booking deleted successfully");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error deleteing booking", ex);
                return ApiResponse<bool>.ErrorResponse("Failed to delete booking", ex.Message);
            }
        }


        private static data_Booking MapperData(business_Booking booking) //Business data
        {
            return new data_Booking
            {
                BookingId = booking.BookingId,
                BusinessId = booking.BusinessId,
                ServiceId = booking.ServiceId,
                CustomerId = booking.CustomerId,
                StartAtUtc = booking.StartAtUtc,
                EndAtUtc = booking.EndAtUtc,
                Status = booking.Status,
                Notes = booking.Notes
               
            };
        }

        private static business_Booking RevMap(data_Booking booking)//data business
        {
            return new business_Booking
            {
                BookingId = booking.BookingId,
                BusinessId = booking.BusinessId,
                ServiceId = booking.ServiceId,
                CustomerId = booking.CustomerId,
                StartAtUtc = booking.StartAtUtc,
                EndAtUtc = booking.EndAtUtc,
                Status = booking.Status,
                Notes = booking.Notes,
                CreatedAtUtc = booking.CreatedAtUtc,
                UpdatedAtUtc = booking.UpdatedAtUtc
            };

        }

    }
}
