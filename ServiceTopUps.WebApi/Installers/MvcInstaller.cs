using FluentValidation.AspNetCore;
using ServiceTopUps.WebApi.Filters;
using ServiceTopUps.WebApi.Installers.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

namespace ServiceTopUps.WebApi.Installers
{
    public class MvcInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddRouting(options => options.LowercaseUrls = true);

            //services.AddControllers().AddFluentValidation().AddJsonOptions(x =>
            //{
            //    x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            //});

            services.AddMvc(
                config =>
                {
                    config.Filters.Add(typeof(GlobalExceptionFilter));
                });

            services.AddHttpContextAccessor();
        }
    }

}
