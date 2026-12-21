using ClinicManagement.Contexts;
using ClinicManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation($"Applying {pending.Count} pending Migrations");
                await dbContext.Database.MigrateAsync();
            }

            var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

            await ClinicDataSeeder.SeedAsync(dbContext, filesPath, logger);
            await DoctorDataSeeder.SeedAsync(dbContext, filesPath, logger);
        }
    }
}
