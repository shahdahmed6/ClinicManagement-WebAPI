using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagement.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext,string filePath, ILogger logger, CancellationToken ct = default)
        {
            if(!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filePath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);

                logger.LogInformation($"Seeded {clinics.Count} clinics");
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<T> LoadFromJson<T>(string folder,string fileName)
        {
            var path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed file not found: {path}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
