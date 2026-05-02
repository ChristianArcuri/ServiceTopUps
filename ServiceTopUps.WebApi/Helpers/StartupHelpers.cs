using Intermex.Online.Common.WebApi.IdentityServer.Configuration;
using ServiceTopUps.Core.Application.Models;
using System.IdentityModel.Tokens.Jwt;

namespace ServiceTopUps.WebApi.Helpers
{
    public static class StartupHelpers
    {
        public static void ConfigureAuthentication(this IServiceCollection services,
            IWebHostEnvironment env, AppOptions appOptions, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {

            services.AddAuthentication(appOptions.IdentityServerSettings.OpenIdConnectOptions.SignInScheme)
                .AddIdentityServerAuthentication(appOptions.IdentityServerSettings.OpenIdConnectOptions.SignInScheme, options =>
                {
                    options.Authority = appOptions.IdentityServerSettings.OpenIdConnectOptions.Authority;
                    options.RequireHttpsMetadata = false;

                    options.ApiName = appOptions.IdentityServerSettings.OpenIdConnectOptions.ClientId;
                    options.ApiSecret = appOptions.IdentityServerSettings.OpenIdConnectOptions.ClientSecret;

                    options.JwtBearerEvents = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
                    {
                        OnTokenValidated = e =>
                        {
                            var jwt = e.SecurityToken as JwtSecurityToken;
                            var type = jwt?.Header.Typ;

                            return Task.CompletedTask;
                        }
                    };
                });
            services.AddAuthentication("Private")
                .AddIdentityServerAuthentication("Private", options =>
                {
                    var settings = configuration.GetSection("IdentityServerSettingsForPrivateApi").Get<IdentityServerSettingsForPrivateApiSettings>();
                    if (settings != null)
                        options.Authority = settings.OpenIdConnectOptions.Authority;
                });

            if (env.IsDevelopment())
            {
                Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;
            }

        }

        public static IServiceCollection AddAdminApiCors(this IServiceCollection services, AdminApiConfiguration adminApiConfiguration)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(
                    builder =>
                    {
                        if (adminApiConfiguration.CorsAllowAnyOrigin)
                        {
                            builder.AllowAnyOrigin();
                        }
                        else
                        {
                            builder.WithOrigins(adminApiConfiguration.CorsAllowOrigins);
                        }

                        builder.AllowAnyHeader();
                        builder.AllowAnyMethod();
                    });
            });

            return services;
        }
    }
}
