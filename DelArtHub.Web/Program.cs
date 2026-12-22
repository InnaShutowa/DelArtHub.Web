using DelArtHub.Core.Data;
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
            builder.WebHost.UseUrls("http://0.0.0.0:5001");

            builder.Services.AddDbContext<DelArtHubDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DelArtHub")));
            builder.Services.AddScoped<IUserService, UserService>();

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

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapPrometheusScrapingEndpoint();

            app.MapControllers();

            app.Run();
        }
    }
}
