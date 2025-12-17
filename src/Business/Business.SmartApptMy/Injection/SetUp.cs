using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.SmartApptMy.Services.Implementation;
using BusinessLogic.SmartApptMy.Services;
using BusinessLogic.SmartApptMy.Services.Implementation;
using Common.Injection.SetUp;
using Data.SmartApptMy.SQL.Injection;
using Data.SmartApptMy.SQL.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogic.SmartApptMy.Injection
{
    public static class SetUp
    {
        //public static void AddBusinessLayer(this IServiceCollection services)
        //{
        //    services.AddDataLayer();
        //    services.AddCommonLayer();

        //    services.AddTransient<IAvailableHoursService, AvailableHoursService>();
        //    services.AddTransient<IBookingService, ClientService>();
        //    services.AddTransient<IBookingService_BO, Booking_BO_Service>();
        //    services.AddTransient<IBusinessService, Business_BO_Service>();
        //    services.AddTransient<ICustomerService, Customer_BO_Service>();
        //    services.AddTransient<IHolidayService, Holiday_BO_Service>();
        //    services.AddTransient<IOpeningHoursService, OpeningHours_BO_Service>();
        //    services.AddTransient<IServiceService, Service_BO_Service>();
        //    services.AddTransient<ICalendarMonthlyService, CalendarMonthlyService>();
        //}


        public static IServiceCollection AddBusinessLayer(this IServiceCollection services, IConfiguration config)
        {
            services.AddCommonLayer();
            services.AddDataLayer(config);


            
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IBookingService_BO, Booking_BO_Service>();
            services.AddScoped<IBusinessService, Business_BO_Service>();
            services.AddScoped<ICustomerService, Customer_BO_Service>();
            services.AddScoped<IHolidayService, Holiday_BO_Service>();
            services.AddScoped<IOpeningHoursService, OpeningHours_BO_Service>();
            services.AddScoped<IServiceService, Service_BO_Service>();


            return services;
        }
    }
}
