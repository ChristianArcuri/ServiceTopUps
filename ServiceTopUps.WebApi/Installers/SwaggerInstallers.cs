using ServiceTopUps.WebApi.Installers.Contracts;
using ServiceTopUps.WebApi.Installers.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using System;

namespace ServiceTopUps.WebApi.Installers
{
    public class SwaggerInstallers : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc(this.GetSwaggerSetting<string>("Document:Info:Version", configuration), new OpenApiInfo()
                {
                    Title = this.GetSwaggerSetting<string>("Document:Info:Title", configuration),
                    Version = this.GetSwaggerSetting<string>("Document:Info:Version", configuration),
                    License = new OpenApiLicense
                    {
                        Name = "MIT License",
                        Url = new Uri("https://opensource.org/licenses/MIT")
                    },
                    Contact = new OpenApiContact
                    {
                        Name = "API support",
                        Email = "support@example.com",
                        Url = new Uri("https://example.com/")
                    }
                });

                swagger.EnableApiXmlDocumentation();

                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });

                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}

                    }
                });
            });

        }

        IConfigurationSection swaggerSettings;

        private T GetSwaggerSetting<T>(string key, IConfiguration configuration)
        {
            if (swaggerSettings == null)
                swaggerSettings = configuration.GetSection("Swagger");
            return swaggerSettings.GetValue<T>(key);
        }
    }
}
