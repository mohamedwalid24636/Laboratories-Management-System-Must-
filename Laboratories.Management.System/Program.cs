using Domain.RepositoriesAbstractions;
using Laboratories.Management.System.OpenApi;
using Laboratories.Management.System.Middlewares;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using Persistence.Repositories;
using Services;
using Services.Abstractions;

namespace Laboratories.Management.System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services Container

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddProblemDetails();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Laboratories Management API",
                    Version = "v1",
                    Description = "API for managing laboratories."
                });
                c.OperationFilter<RemoveIdFromPostRequestBodyFilter>();
            });

            /* Store DbContext Service */
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            /*Allow Dependency Injection*/
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<ILabService, LabService>();
            builder.Services.AddScoped<IDeviceService, DeviceService>();
            builder.Services.AddScoped<IFacilityService, FacilityService>();
            builder.Services.AddScoped<IBuildingService, BuildingService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IHardwareService, HardwareService>();
            builder.Services.AddScoped<ISoftwareService, SoftwareService>();
            builder.Services.AddScoped<IReportService, ReportService>();
            builder.Services.AddScoped<IRequestService, RequestService>();
            builder.Services.AddScoped<IStudentIssueService, StudentIssueService>();
            builder.Services.AddScoped<IImageService, ImageService>();
            builder.Services.AddScoped<ITimeSlotService, TimeSlotService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            builder.Services.AddScoped<IMintorReportService, MintorReportService>();

            #endregion Services Container

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Laboratories Management API v1");
                });
            }

            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}