using ClinicManagement.Contexts;
using ClinicManagement.Profiles;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace ClinicManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services
            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // Lets a request send the title as "Consultant" instead of 0.
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });
            //builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            #endregion

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            #region Middlewares
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();
            #endregion

            app.Run();
        }
    }
}
