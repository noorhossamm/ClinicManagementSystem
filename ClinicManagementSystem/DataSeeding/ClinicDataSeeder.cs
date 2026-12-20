using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagementSystem.DataSeeding
{
    public static class ClinicDataSeeder
    {

        public static async Task DataSeeder(ClinicDbContext dbContext,string folderPath,ILogger logger,CancellationToken ct=default)
        {

            if(!await dbContext.Clinics.AnyAsync())
            {
                var clinics = LoadDataFromJson<Clinic>(folderPath, "clinics.json");

                dbContext.AddRange(clinics);
                logger.LogInformation($"Seeded Clinics :{clinics.Count} clinics");

            }


            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync();


        }

        private static List<T> LoadDataFromJson<T>(string folderPath,string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed File Not Founded in Path:{filePath}");
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(new JsonStringEnumConverter());


            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(filePath),options) ?? [];
        }
    }
}
