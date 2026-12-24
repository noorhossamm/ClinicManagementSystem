
using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Extensions;
using ClinicManagementSystem.Profiles;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Repositories.Implementation;
using ClinicManagementSystem.Services.Contract;
using ClinicManagementSystem.Services.Implementation;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            //Object from Controller Created By Clr
            //Automatic Model Binding based on parameter type
            //Automatic model state Validation
            //Response Formatting 

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            //Register Needed services to make json Document [Open Api Documentation]


            builder.Services.AddEndpointsApiExplorer();
            //Register nedded services to make swagger fdeal and test minimal apis


            builder.Services.AddSwaggerGen();

            //Register needed services for swagger to generate api documentaion [Swagger Documentation]

            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();



            builder.Services.AddAutoMapper(x =>
            {
                x.AddProfile(new MappingProfile());
            });


            var app = builder.Build();

          await  app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // app.MapOpenApi();

                //app.MapOpenApi("openapi/v2.json");
                //Creat end point [link]  to open json documentation


                //https:localhost:456/openapi/v1.json

                app.UseSwagger();

                //middleware load generated document to be accessible over http
                // http:localhost:port/swagger/v1.json

                app.UseSwaggerUI();

                //Middleware allow load api document & test via NIce GUI 

            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            //Any request coming make it reach right resource [controller] and functionality need to do with  this controller[end point]
            // IN FINAL DESTINATION : Make we call method inside api controller => End point

            app.Run();
        }
    }
}
