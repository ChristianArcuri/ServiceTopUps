using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Text.Json;
using Intermex.Online.Common.Services.Definitions.Contracts;
using Intermex.Online.Common.WebApi.IdentityServer.Configuration;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.Models;
using ServiceTopUps.Infrastructure;
using ServiceTopUps.Persistence.Connections;
using ServiceTopUps.Persistence.Repositories.Wiresearch;
using ServiceTopUps.WebApi.Authorization;
using ServiceTopUps.WebApi.Helpers;
using ServiceTopUps.WebApi.Installers.Extensions;
using MicroElements.Swashbuckle.FluentValidation.AspNetCore;
using Microsoft.ApplicationInsights.DependencyCollector;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace ServiceTopUps.WebApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            CurrentEnvironment = env;
        }

        public IConfiguration Configuration { get; }
        private IWebHostEnvironment CurrentEnvironment { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddOptions();
            services.AddFluentValidationRulesToSwagger();
            services.AddApplicationInsightsTelemetry();
            services.ConfigureTelemetryModule<DependencyTrackingTelemetryModule>((module, o) => { module.EnableSqlCommandTextInstrumentation = true; });
            services.Configure<AppOptions>(Configuration);
            services.AddSingleton(provider => new RedisDatabaseInfo(GetRedisSetting<int>("DataBase")));
            services.AddScoped<ICacheService, RedisCacheService>();
            services.AddSingleton<IConnectionMultiplexer>(provider => ConnectionMultiplexer.Connect(this.GetLazyConfigOptions().Value));
            services.AddSingleton(provider => Configuration.GetSection("DingSettings").Get<DingSettings>());
            services.AddSingleton(provider => Configuration.GetSection("LaunchDarklySettings").Get<LaunchDarklySettings>());
            services.AddSingleton(provider => Configuration.GetSection("SendgridSettings").Get<SendgridSettings>());

            services.AddApiVersioning(o =>
            {
                o.AssumeDefaultVersionWhenUnspecified = true;
                o.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                o.ReportApiVersions = true;
                o.ApiVersionReader = ApiVersionReader.Combine(
                    new HeaderApiVersionReader("API-Version"));
            });
            services.AddVersionedApiExplorer(
                options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                });


            services.InstallServicesInAssembly(Configuration);

            
            var appOptions = Configuration.Get<AppOptions>();
            services.ConfigureAuthentication(CurrentEnvironment, appOptions, Configuration);
            services.AddAuthorization(options =>
            {
                options.AddPolicy("HealthCheckKeyPolicy", policy =>
                {
                    policy.Requirements.Add(new HealthCheckKeyRequirement());
                });
            });
            var healthCheckKeys = Configuration.GetSection("HealthCheckKeys").Get<Dictionary<string, string>>();
            services.AddSingleton(healthCheckKeys);
            services.AddScoped<IAuthorizationHandler, HealthCheckKeyHandler>();
            services.AddHealthChecks();
        }
        private static Task WriteResponse(HttpContext context, HealthReport healthReport)
        {
            try
            {
                context.Response.ContentType = "application/json; charset=utf-8";
                var options = new JsonWriterOptions { Indented = true };
                using var memoryStream = new MemoryStream();
                using (var jsonWriter = new Utf8JsonWriter(memoryStream, options))
                {
                    jsonWriter.WriteStartObject();
                    jsonWriter.WriteString("status", healthReport.Status.ToString());
                    jsonWriter.WriteStartObject("results");

                    foreach (var healthReportEntry in healthReport.Entries)
                    {
                        jsonWriter.WriteStartObject(healthReportEntry.Key);
                        jsonWriter.WriteString("status", healthReportEntry.Value.Status.ToString());
                        jsonWriter.WriteEndObject();
                    }
                    jsonWriter.WriteEndObject();
                    jsonWriter.WriteEndObject();
                }
                return context.Response.WriteAsync(
                    Encoding.UTF8.GetString(memoryStream.ToArray()));
            }
            catch
            {
                return context.Response.WriteAsync(AppConstants.GetHealthStatusError);
            }
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "api/{controller}/{id?}");
            });

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint(GetSwaggerSetting<string>("UI:EndPoint:Url"), GetSwaggerSetting<string>("UI:EndPoint:Name"));
                c.RoutePrefix = string.Empty;
            });

            var endpointRouter = app as IEndpointRouteBuilder;
            endpointRouter?.MapHealthChecks("/healthz",
                new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
                {
                    ResponseWriter = WriteResponse
                })
            .RequireAuthorization("HealthCheckKeyPolicy");
        }

        #region Configuration

        IConfigurationSection redisSettings;
        private T GetRedisSetting<T>(string key)
        {
            if (redisSettings == null)
                redisSettings = this.Configuration.GetSection("Redis");
            return redisSettings.GetValue<T>(key);
        }

        IConfigurationSection swaggerSettings;
        private T GetSwaggerSetting<T>(string key)
        {
            if (swaggerSettings == null)
                swaggerSettings = this.Configuration.GetSection("Swagger");
            return swaggerSettings.GetValue<T>(key);
        }

        private Lazy<ConfigurationOptions> GetLazyConfigOptions()
        {
            return new Lazy<ConfigurationOptions>(() =>
            {
                var configOptions = new ConfigurationOptions
                {
                    ClientName = "LazyRedisConnection",
                    ConnectTimeout = 100000,
                    SyncTimeout = 100000,
                    AllowAdmin = GetRedisSetting<bool>("AllowAdmin"),
                    DefaultDatabase = GetRedisSetting<int>("DataBase"),
                    AbortOnConnectFail = GetRedisSetting<bool>("AbortConnect"),
                    Password = GetRedisSetting<string>("Password"),
                    Ssl = true
                };
                configOptions.EndPoints.Add(GetRedisSetting<string>("Server"));
                return configOptions;
            });
        }

        #endregion
    }
}
