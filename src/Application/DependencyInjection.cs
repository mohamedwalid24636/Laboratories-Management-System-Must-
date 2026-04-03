using Application.Interfaces.Services;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<ILabService, LabService>();
            services.AddScoped<IDeviceService, DeviceService>();
            services.AddScoped<IFacilityService, FacilityService>();
            services.AddScoped<IBuildingService, BuildingService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IHardwareService, HardwareService>();
            services.AddScoped<ISoftwareService, SoftwareService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped<IStudentIssueService, StudentIssueService>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<ITimeSlotService, TimeSlotService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<IMentorReportService, MentorReportService>();

            return services;
        }
    }
}
