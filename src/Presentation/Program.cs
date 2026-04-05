using Application;
using Application.Shared;
using Laboratories.Management.System.Middlewares;
using Microsoft.AspNetCore.Mvc;
using Persistence;
using Shared.ErrorModels;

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
            });

            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);



            #region Bad Reuest Validation Error Configuration

            builder.Services.Configure<ApiBehaviorOptions>((Config) =>
            {
                Config.InvalidModelStateResponseFactory = (Context) =>
                {
                    var Errors = Context.ModelState.Where(M => M.Value.Errors.Any())
                    .Select(M => new ValidationError()
                    {
                        Field = M.Key,
                        Errors = M.Value.Errors.Select(E => E.ErrorMessage)
                    });
                    var Response = new ValidationErrorToReturn()
                    {
                        ValidationErrors = Errors
                    };


                    return new BadRequestObjectResult(Response);
                };

            });

            #endregion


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