using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.DB;
using Data.SmartApptMy.SQL.Services;
using Data.SmartApptMy.SQL.Services.RepositoryImplementtion;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Data.SmartApptMy.SQL.Injection
{
    public static class SetUp
    {
        //public static void AddDataLayer(this IServiceCollection services)
        //{
        //    services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
           
        //    services.AddScoped<IBookingRepository, BookingRepository>();
        //    services.AddScoped<IBookingRepository_BO, BookingRepository_BO>();
        //    services.AddScoped<IBusinessRepository, BusinessRepository>();
        //    services.AddScoped<ICustomerRepository, CustomerRepository>();
        //    services.AddScoped<IHolidayRepository, HolidayRepository>();
        //    services.AddScoped<IOpeningHoursRepository, OpeningHoursRepository>();
        //    services.AddScoped<IServiceRepository, ServiceRepository>();
           
        //}



        public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration config)
        {

            //services.AddScoped<IDbConnection>(sp =>
            //{
            //    var connectionString = config.GetConnectionString("DefaultConnection");
            //    return new SqlConnection(connectionString);
            //});


            services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IBookingRepository_BO, BookingRepository_BO>();
            services.AddScoped<IBusinessRepository, BusinessRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IHolidayRepository, HolidayRepository>();
            services.AddScoped<IOpeningHoursRepository, OpeningHoursRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();


            return services;
        }

    }
}
