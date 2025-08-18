using Microsoft.EntityFrameworkCore;
using REMS.API.Helpers;
using REMS.API.Models;

namespace REMS.API.Data
{
    public static class DbInitializer
    {
        public static void Initialize(REMSDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if admin user exists
            if (!context.Users.Any(u => u.Role == UserRole.Admin))
            {
                var passwordHelper = new PasswordHelper();
                var hashedPassword = passwordHelper.HashPassword("Admin123!@#");

                var adminUser = new User
                {
                    Name = "Admin",
                    Email = "admin@rems.com",
                    Password = hashedPassword,
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                context.SaveChanges();
            }
        }
    }
}
