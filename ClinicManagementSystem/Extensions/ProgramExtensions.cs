using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Extensions
{
    public static class ProgramExtensions
    {

        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();


            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if(pending.Count>0)
            {
                await dbContext.Database.MigrateAsync();
                logger.LogInformation($"Applying {pending.Count} Migrations");
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            await ClinicDataSeeder.DataSeeder(dbContext, folderPath, logger);
        }
    }
}
