using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
using BusinessLogic.SmartApptMy.Services;
using BusinessLogic.SmartApptMy.Services.Implementation;
using Common.Logging;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;

namespace Business.SmartApptMy.Services.Implementation
{
    public class ClientService : IClientService
    {

        protected readonly IOpeningHoursRepository _openingHoursRepository;
        protected readonly IServiceRepository _serviceRepository;
        protected readonly IHolidayRepository _holidayRepository;
        protected readonly IBookingRepository _bookingRepository;
        protected readonly ILoggerService<ClientService> _logger;
        public ClientService
            (IOpeningHoursRepository openingHoursRepository,
            IServiceRepository serviceRepository,
            IHolidayRepository holidayRepository,
            IBookingRepository bookingRepository,
            ILoggerService<ClientService> logger)
        {
            _openingHoursRepository = openingHoursRepository;
            _serviceRepository = serviceRepository;
            _holidayRepository = holidayRepository;
            _bookingRepository = bookingRepository;
            _logger = logger;
        }


        public virtual async Task<ApiResponse<IEnumerable<business_AvailableSlot>>> GetAvailableHoursAsync(
           int businessId, int serviceId, DateOnly date)
        {
            _logger.LogInfo("Begin sarching for available hourse");
            try
            {
                if (businessId <= 0 || serviceId <= 0)
                {
                    return ApiResponse<IEnumerable<business_AvailableSlot>>.ValidationError
                        ("Invalid BusinessId or ServiceId");
                }
                data_ServiceEntity? service = await _serviceRepository.GetByIdAsync(serviceId);

                if (service == null)
                {
                    _logger.LogWarning("Service not found");
                    return ApiResponse<IEnumerable<business_AvailableSlot>>.NotFound("Service not found");
                }

                if (service.BusinessId != businessId)
                {
                    return ApiResponse<IEnumerable<business_AvailableSlot>>.ValidationError
                        ("Service does not belong to this business");
                }

                if (!service.IsActive)
                {
                    return ApiResponse<IEnumerable<business_AvailableSlot>>.ValidationError("Service is not active");
                }

                TimeSpan duration = TimeSpan.FromMinutes(service.DurationMin);

                var monthStart = new DateOnly(date.Year, date.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                var holidays = await _holidayRepository.GetHolidaysByDateRangeAsync(businessId, monthStart, monthEnd);
                bool isHoliday = holidays.Any(h => DateOnly.FromDateTime(h.HolidayDate) == date);

                if (isHoliday)
                {
                    var holidaySlot = new business_AvailableSlot
                    {
                        BusinessId = businessId,
                        ServiceId = serviceId,
                        StartTime = date.ToDateTime(TimeOnly.MinValue),
                        EndTime = date.ToDateTime(new TimeOnly(23, 59, 59)),
                        IsHoliday = true
                    };
                    return ApiResponse<IEnumerable<business_AvailableSlot>>.SuccessResponse(
                        new[] { holidaySlot },
                        "Date is holiday - no regular slots available");
                }

                int dayOfWeek = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
                data_OpeningHours opening = await _openingHoursRepository.GetByBusinessAndDayAsync(
                    businessId, (byte)dayOfWeek);

                if (opening == null || opening.OpenTime >= opening.CloseTime)
                {
                    _logger.LogInfo($"Business {businessId} is closed on {date:yyyy-MM-dd}");
                    return ApiResponse<IEnumerable<business_AvailableSlot>>.SuccessResponse(
                        Enumerable.Empty<business_AvailableSlot>(),
                        "Business is closed on this day");
                }

                _logger.LogInfo("Working hours are : {opening.OpenTime} - {opening.CloseTime}");

                DateTime dayStart = date.ToDateTime(TimeOnly.MinValue);
                var dayEnd = date.ToDateTime(new TimeOnly(23, 59, 59));

                var bookings = await _bookingRepository.GetBookingByDateRangeAsync(
                    businessId, serviceId, dayStart, dayEnd);

                var bookedIntervals = bookings
                        .Where(b => b.Status != "Cancelled")
                        .Select(b => (b.StartAtUtc, b.EndAtUtc))
                        .ToList();

                List<business_AvailableSlot> availableSlots = new List<business_AvailableSlot>();


                DateTime openTime = date.ToDateTime(TimeOnly.FromTimeSpan(opening.OpenTime));
                DateTime closeTime = date.ToDateTime(TimeOnly.FromTimeSpan(opening.CloseTime));


                DateTime current = openTime;

                while (current + duration <= closeTime)
                {
                    DateTime endTime = current.Add(duration);

                    bool isBooked = bookedIntervals.Any(b =>
                        current <= b.EndAtUtc && endTime >= b.StartAtUtc);

                    if (!isBooked)
                    {
                        availableSlots.Add(new business_AvailableSlot
                        {
                            BusinessId = businessId,
                            ServiceId = serviceId,
                            StartTime = current,
                            EndTime = endTime,
                            IsHoliday = false
                        });
                    }
                    current = current.Add(duration);
                }
                _logger.LogInfo("The calculate process has finished}");

                return ApiResponse<IEnumerable<business_AvailableSlot>>.SuccessResponse(
                    availableSlots,
                    "Available slots retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error calculating available slots for date {date:yyyy-MM-dd}", ex);
                return ApiResponse<IEnumerable<business_AvailableSlot>>.ErrorResponse(
                    "Failed to calculate available slots",
                    ex.Message);
            }

        }


        public virtual async Task<ApiResponse<IEnumerable<business_CalendarMonthly>>> GetCalendarMonthlyAsync
            (int businessId, int year, int month)
        {
            try
            {
                if (businessId <= 0)
                {
                    return ApiResponse<IEnumerable<business_CalendarMonthly>>.ValidationError("Invalid Id");
                }

                if (year < 2000 || year > 2100)
                {
                    return ApiResponse<IEnumerable<business_CalendarMonthly>>.ValidationError("Invalid year");
                }

                if (month < 1 || month > 12)
                {
                    return ApiResponse<IEnumerable<business_CalendarMonthly>>.ValidationError("Invalid month");
                }

                DateOnly startDate = new DateOnly(year, month, 1);
                DateOnly endDate = startDate.AddMonths(1).AddDays(-1);

                IEnumerable<data_Holiday> holidays = await _holidayRepository.GetHolidaysByDateRangeAsync(businessId, startDate, endDate);

                var holidayDates = new HashSet<DateOnly>();
                foreach (var holiday in holidays)
                {
                    holidayDates.Add(DateOnly.FromDateTime(holiday.HolidayDate));
                }

                var openingHours = await _openingHoursRepository.GetAllAsync(businessId);

                var openingHoursDay = new Dictionary<byte, data_OpeningHours>();

                foreach (var openingHour in openingHours)
                {
                    openingHoursDay[openingHour.DayOfWeek] = openingHour;
                }

                var calendarDays = GenerateCalendarDays
                    (year, month, businessId, holidayDates, openingHoursDay);

                _logger.LogInfo("Successfully generated calendar");
                return ApiResponse<IEnumerable<business_CalendarMonthly>>.SuccessResponse
                    (calendarDays, "Calendar retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error generating calendar", ex);
                return ApiResponse<IEnumerable<business_CalendarMonthly>>.ErrorResponse
                    ("Failed to generate calendar", ex.Message);
            }
        }

        private IEnumerable<business_CalendarMonthly> GenerateCalendarDays
                    (int year, int month, int businessId,
                    HashSet<DateOnly> holidayDates, Dictionary<byte, data_OpeningHours> openingHoursDay)
        {
            int daysInMonth = DateTime.DaysInMonth(year, month);
            List<business_CalendarMonthly> calendarDays = new List<business_CalendarMonthly>(daysInMonth);

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateOnly date = new DateOnly(year, month, day);
                byte dayOfWeek = GetDayOfWeekNumber(date.DayOfWeek);

                bool isHoliday = holidayDates.Contains(date);

                bool hasOpeningHours = openingHoursDay.TryGetValue(dayOfWeek, out var openingHours);

                bool isClosed = isHoliday || !hasOpeningHours;


                var calendar = new business_CalendarMonthly
                {
                    Date = date,
                    IsClosed = isClosed,
                    IsHoliday = isHoliday,
                };

                calendarDays.Add(calendar);
            }
            return calendarDays;
        }

        private byte GetDayOfWeekNumber(DayOfWeek dayOfWeek)
        {
            return (byte)(dayOfWeek == DayOfWeek.Sunday ? 7 : (int)dayOfWeek);
        }
    
        public virtual async Task<ApiResponse<IEnumerable<business_Booking>>> GetBookingByDateRangeAsync(
               int businessId,
               int serviceId,
               DateTime startDate,
               DateTime endDate)
        {
            
            try
            {
                if (businessId <= 0)
                {
                    _logger.LogWarning("Inavlid businessid");
                    return ApiResponse<IEnumerable<business_Booking>>.ValidationError("Invalid businessId");
                }

                if (startDate > endDate)
                {
                    _logger.LogWarning("Start date must be before end date");
                    return ApiResponse<IEnumerable<business_Booking>>.ValidationError("Start date must be before or equal to end date");
                }

                IEnumerable<data_Booking> bookings = await _bookingRepository.GetBookingByDateRangeAsync
                    (businessId, serviceId, startDate, endDate);

                if (bookings == null || !bookings.Any())
                {
                    return ApiResponse<IEnumerable<business_Booking>>.SuccessResponse(Enumerable.Empty<business_Booking>(), "No bookings found");
                }

                IEnumerable<business_Booking> res = bookings.Select(RevMap);

                _logger.LogInfo("Bookings have found");

                return ApiResponse<IEnumerable<business_Booking>>.SuccessResponse(res);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while fetching bookings by date range", ex);
                return ApiResponse<IEnumerable<business_Booking>>.ErrorResponse("An error occurred while retrieving bookings", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<IEnumerable<business_Booking>>> GetCustomerBookingsAsync(int customerId)
        {
            try
            {
                if (customerId <= 0)
                {
                    _logger.LogWarning("Invalid customerId");
                    return ApiResponse<IEnumerable<business_Booking>>.ValidationError("Invalid customerId");
                }

                IEnumerable<data_Booking> bookings = await _bookingRepository.GetCustomerBookingsAsync(customerId);
                
                if (bookings == null || !bookings.Any())
                {
                    _logger.LogInfo("Client has not bookings");
                    return ApiResponse<IEnumerable<business_Booking>>.SuccessResponse
                        (Enumerable.Empty<business_Booking>(), "No bookings found for this customer");
                }

                IEnumerable<business_Booking> res = bookings.Select(RevMap);
                _logger.LogInfo("Bookings have loaded");

                return ApiResponse<IEnumerable<business_Booking>>.SuccessResponse(res);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error occurred while fetching bookings for customer", ex);
                return ApiResponse<IEnumerable<business_Booking>>.ErrorResponse("An error occurred while retrieving customer bookings", ex.Message);
            }
        }

        public virtual async Task<ApiResponse<int>> CancelOldBookingsAsync(int daysOld)
        {
            try
            {
                if (daysOld <= 0)
                {
                    _logger.LogWarning("Invalid number of days");
                    return ApiResponse<int>.ValidationError("Number of days must be positive");
                }

                int cancel = await _bookingRepository.CancelOldBookingsAsync(daysOld);

                _logger.LogInfo("Booking has cancelled");
                return ApiResponse<int>.SuccessResponse(cancel, "Booking has been cancelled");
            }
            catch(Exception ex)
            {
                _logger.LogError("Error accure booking have not cancelled");
                return ApiResponse<int>.ErrorResponse("An error occurred while cancelling old bookings", ex.Message);
            }
        }

        public virtual async Task UpdateStatusAsync(int bookingId, string newStatus)
        {
            try
            {
                if (bookingId <= 0)
                {
                    _logger.LogWarning("Inavlid Id");
                    throw new ArgumentException("Invalid bookingId");
                }
                if (string.IsNullOrWhiteSpace(newStatus))
                {
                    _logger.LogWarning("Status field is empty");
                    throw new ArgumentException("Enter status");
                }

                await _bookingRepository.UpdateStatusAsync(bookingId, newStatus);
                _logger.LogInfo("Is updated");
            }
            catch(Exception ex)
            {
                _logger.LogError("Is not updated", ex);
                throw;
            }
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
