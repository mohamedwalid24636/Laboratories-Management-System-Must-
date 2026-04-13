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
        public static async Task SeedSuperAdminAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<StoreDbContext>();

            // This ensures the database is created and migrations are applied
            await context.Database.MigrateAsync();

            const string superAdminEmail = "superadmin@mustlabs.com";

            // Ensure one SuperAdmin account exists and is verified.
            var superAdminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == superAdminEmail);

            if (superAdminUser == null)
            {
                superAdminUser = new User
                {
                    Name = "System SuperAdmin",
                    Email = superAdminEmail,
                    UserName = BuildUserName(superAdminEmail),
                    Role = UserRole.SuperAdmin,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("SuperAdmin@123"),
                    IsEmailVerified = true
                };

                await context.Users.AddAsync(superAdminUser);
            }
            else
            {
                superAdminUser.Role = UserRole.SuperAdmin;
                superAdminUser.IsEmailVerified = true;
                if (string.IsNullOrWhiteSpace(superAdminUser.PasswordHash))
                {
                    superAdminUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword("SuperAdmin@123");
                }

                context.Users.Update(superAdminUser);
            }

            await context.SaveChangesAsync();
        }

        private static string BuildUserName(string email)
        {
            var atIndex = email.IndexOf('@');
            return atIndex > 0 ? email[..atIndex] : email;
        }

        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            await SeedSuperAdminAsync(serviceProvider);
        }
    }
}