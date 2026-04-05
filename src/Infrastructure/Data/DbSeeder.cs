using BCrypt.Net;
using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Data.DbContexts;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Persistence.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<StoreDbContext>();
            
            // This ensures the database is created and migrations are applied
            await context.Database.MigrateAsync();

            // Seed Admin User
            if (!await context.Users.AnyAsync(u => u.Role == UserRole.Admin))
            {
                var adminUser = new User
                {
                    Name = "System Admin",
                    Email = "admin@mustlabs.com",
                    Role = UserRole.Admin,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                };

                await context.Users.AddAsync(adminUser);
                await context.SaveChangesAsync();
            }
        }
    }
}