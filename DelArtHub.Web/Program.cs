using Amazon.S3;

using DelArtHub.Common.Interfaces;
using DelArtHub.Common.Models;
using DelArtHub.Common.Services.Storages;
using DelArtHub.Data;
using DelArtHub.Services.Admins.DanceStyles;
using DelArtHub.Services.Admins.Media;
using DelArtHub.Services.Clients.DanceStyles;
using DelArtHub.Services.Clients.LevelOfTrainings;
using DelArtHub.Services.Clients.Prices;
using DelArtHub.Services.Clients.Schedules;
using DelArtHub.Services.Clients.Users;
using DelArtHub.Web.Authorization;
using DelArtHub.Web.Controllers.Admins.DanceStyles;
using DelArtHub.Web.Controllers.Admins.Media;
using DelArtHub.Web.Controllers.Clients.FileStorage;

using DotNetEnv;

using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using OpenTelemetry.Metrics;

namespace DelArtHub.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var envPath = File.Exists("DelArtHub.Web.csproj") ? Path.Combine("..", ".env") : ".env";
            if (File.Exists(envPath))
            {
                Env.NoClobber().Load(envPath);
            }

            var seedAdmin = args.Contains("--seed-admin");
            var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--seed-admin").ToArray());

            var port = Environment.GetEnvironmentVariable("PORT") ?? "5001";
            builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

            builder.Services.AddDbContext<DelArtHubDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DelArtHub")));
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IDanceStyleService, DanceStyleService>();
            builder.Services.AddScoped<IAdminDanceStyleService, AdminDanceStyleService>();
            builder.Services.AddScoped<IAdminMediaService, AdminMediaService>();
            builder.Services.AddScoped<ILevelOfTrainingService, LevelOfTrainingService>();
            builder.Services.AddScoped<IPriceService, PriceService>();
            builder.Services.AddScoped<IScheduleService, ScheduleService>();

            builder.Services.AddOptions<YandexStorageOptions>()
                .BindConfiguration("ObjectStorage")
                .Validate(options => !string.IsNullOrWhiteSpace(options.BucketName)
                    && !string.IsNullOrWhiteSpace(options.Region)
                    && Uri.TryCreate(options.ServiceUrl, UriKind.Absolute, out var url)
                    && url.Scheme == Uri.UriSchemeHttps
                    && !string.IsNullOrWhiteSpace(options.AccessKeyId)
                    && !string.IsNullOrWhiteSpace(options.SecretAccessKey),
                    "ObjectStorage requires BucketName, Region, an HTTPS ServiceUrl, AccessKeyId and SecretAccessKey.");
            builder.Services.AddSingleton<IAmazonS3>(provider =>
            {
                var options = provider.GetRequiredService<IOptions<YandexStorageOptions>>().Value;
                var config = new AmazonS3Config
                {
                    ServiceURL = options.ServiceUrl,
                    AuthenticationRegion = options.Region,
                    ForcePathStyle = true,
                    RequestChecksumCalculation = Amazon.Runtime.RequestChecksumCalculation.WHEN_REQUIRED
                };

                return new AmazonS3Client(options.AccessKeyId, options.SecretAccessKey, config);
            });
            builder.Services.AddScoped<IFileStorageService, YandexStorageService>();
            builder.AddAdminIdentity();
            var adminEnabled = builder.AddAdminJwt();

            // Add services to the container.
            builder.Services.AddControllers(options =>
            {
                if (!builder.Environment.IsDevelopment())
                {
                    options.Conventions.Add(new DisableControllerConvention<TestStorageController>());
                }
                if (!adminEnabled)
                {
                    options.Conventions.Add(new DisableControllerConvention<AdminDanceStyleController>());
                    options.Conventions.Add(new DisableControllerConvention<AdminMediaController>());
                }
            });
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
            if (seedAdmin)
            {
                await using var scope = app.Services.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<AdminSeeder>().SeedAsync();
                return;
            }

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

            if (adminEnabled)
            {
                app.UseRateLimiter();
                app.UseAuthentication();
                app.MapAdminAuth();
            }
            app.UseAuthorization();
            app.MapPrometheusScrapingEndpoint();

            app.MapControllers();

            await app.RunAsync();
        }

        private sealed class DisableControllerConvention<TController> : IControllerModelConvention
        {
            public void Apply(ControllerModel controller)
            {
                if (controller.ControllerType == typeof(TController))
                {
                    controller.Actions.Clear();
                }
            }
        }
    }
}
