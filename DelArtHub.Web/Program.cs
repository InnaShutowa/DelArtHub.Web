using DelArtHub.Core.Data;
using DelArtHub.Services.DanceStyles;
using DelArtHub.Services.LevelOfTrainings;
using DelArtHub.Services.Prices;
using DelArtHub.Services.Schedules;
using DelArtHub.Services.Users;

using Microsoft.EntityFrameworkCore;

using OpenTelemetry.Metrics;

namespace DelArtHub.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); 

            var port = Environment.GetEnvironmentVariable("PORT") ?? "5001";
            builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

            builder.Services.AddDbContext<DelArtHubDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DelArtHub")));
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IDanceStyleService, DanceStyleService>();
            builder.Services.AddScoped<ILevelOfTrainingService, LevelOfTrainingService>();
            builder.Services.AddScoped<IPriceService, PriceService>();
            builder.Services.AddScoped<IScheduleService, ScheduleService>();

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddOpenTelemetry()
                .WithMetrics(metrics =>
                {
                    metrics
                        .AddAspNetCoreInstrumentation()
                        .AddPrometheusExporter();
                });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Client", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5173", 
                            "https://delarthub-client-innashutova.mia0.amvera.dev",
                            "https://delarthub-client-innashutova.mia0.amvera.tech",
                            "https://delart.space")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            var app = builder.Build();
            app.UseCors("Client");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapPrometheusScrapingEndpoint();

            app.MapControllers();

            app.Run();
        }
    }
}
