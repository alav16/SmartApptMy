using Business.SmartApptMy.Services.Implementation;
using BusinessLogic.SmartApptMy.Services;
using BusinessLogic.SmartApptMy.Services.Implementation;
using Common.Logging;
using Common.Logging.Implementation;
using Data.SmartApptMy.SQL.DB;
using Data.SmartApptMy.SQL.Models;
using Data.SmartApptMy.SQL.Services;
using Data.SmartApptMy.SQL.Services.RepositoryImplementtion;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using BusinessLogic.SmartApptMy.Injection;
using Common.Injection.SetUp;

namespace SmartApptMy.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            /* //builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
             //builder.Services.AddScoped<IBusinessRepository, BusinessRepository>();
             //builder.Services.AddScoped<IBusinessService, Business_BO_Service>();
             //builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
             //builder.Services.AddScoped<ICustomerService, Customer_BO_Service>();
             //builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
             //builder.Services.AddScoped<IServiceService, Service_BO_Service>();
             //builder.Services.AddScoped<IBookingRepository, BookingRepository>();
             //builder.Services.AddScoped<IBookingRepsoitory_BO, BookingRepository_BO>();
             //builder.Services.AddScoped<IBookingService, ClientService>();
             //builder.Services.AddScoped<IBookingService_BO, Booking_BO_Service>();
             //builder.Services.AddScoped<IOpeningHoursRepository, OpeningHourseRepository>();
             //builder.Services.AddScoped<IOpeningHoursService, OpeningHours_BO_Services>();
             //builder.Services.AddScoped<IHolidayRepository, HolidayRepository>();
             //builder.Services.AddScoped<IHolidayService, Holiday_BO_Service>();
             //builder.Services.AddScoped<IAvailableHoursRepository, AvailableHoursRepository>();
             //builder.Services.AddScoped<IAvailableHoursService, AvailableHoursService>();
             //builder.Services.AddAutoMapper(typeof(MappingProfile));*/

            //  builder.Services.AddScoped(typeof(ILoggerServiceMy<>), typeof(LoggerService<>));
            //builder.Services.AddLogging();
            //builder.Services.AddBusinessLayer();

            builder.Services.AddBusinessLayer(builder.Configuration);

            builder.Services.AddCommonLayer();

            builder.Services.AddControllers();


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1.0",
                    Title = "SmartApptMyAPI",
                    
                });
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "StudentManagementAPI v1.0");
                    c.RoutePrefix = "swagger";
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
