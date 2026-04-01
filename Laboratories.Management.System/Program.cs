using Domain.RepositoriesAbstractions;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using Persistence.Repositories;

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

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Laboratories Management API",
                    Version = "v1",
                    Description = "API for managing laboratories."
                });
            });

            /* Store DbContext Service */
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            /*Allow Dependency Injection*/
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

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

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}