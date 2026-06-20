using ApoloManillas.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApoloManillas.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            var adminUser = new User
            {
                Email = "admin@apolomanillas.shop",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = "admin"
            };

            context.Users.Add(adminUser);
            await context.SaveChangesAsync();
        }
    }
}