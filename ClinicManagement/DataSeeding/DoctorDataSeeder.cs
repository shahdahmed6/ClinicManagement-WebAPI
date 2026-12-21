using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagement.DataSeeding
{
    public static class DoctorDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext, string filePath, ILogger logger, CancellationToken ct = default)
        {
            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var seeds = LoadFromJson(filePath, "doctors.json");

                // The doctors.json file names its clinic, so the ids come from the clinics already seeded.
                var clinics = await dbContext.Clinics
                    .AsNoTracking()
                    .ToDictionaryAsync(c => c.Name, c => c.Id, ct);

                var doctors = new List<Doctor>();

                foreach (var seed in seeds)
                {
                    if (!clinics.TryGetValue(seed.ClinicName, out var clinicId))
                    {
                        logger.LogWarning($"Skipping doctor {seed.FullName}: clinic '{seed.ClinicName}' was not found");
                        continue;
                    }

                    doctors.Add(new Doctor
                    {
                        FullName = seed.FullName,
                        Email = seed.Email,
                        Phone = seed.Phone,
                        Title = seed.Title,
                        YearsOfExperience = seed.YearsOfExperience,
                        ClinicId = clinicId
                    });
                }

                dbContext.Doctors.AddRange(doctors);

                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);
        }

        private static List<DoctorSeed> LoadFromJson(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed file not found: {path}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<DoctorSeed>>(File.ReadAllText(path), options) ?? [];
        }

        // The seed row as it appears in doctors.json (the clinic is given by name, not by id).
        private class DoctorSeed
        {
            public string FullName { get; set; } = null!;

            public string Email { get; set; } = null!;

            public string Phone { get; set; } = null!;

            public DoctorTitle Title { get; set; }

            public int YearsOfExperience { get; set; }

            public string ClinicName { get; set; } = null!;
        }
    }
}
