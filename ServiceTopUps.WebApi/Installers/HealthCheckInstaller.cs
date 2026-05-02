using System;
using ServiceTopUps.Core.Application.Common;
using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
	public class HealthCheckInstaller : IInstaller
	{
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddSqlServer(configuration.GetConnectionString(AppConstants.ConnectionStrings.Wiresearch), name: AppConstants.ConnectionStrings.Wiresearch)
                .AddSqlServer(configuration.GetConnectionString(AppConstants.ConnectionStrings.TopUpsCatalogs), name: AppConstants.ConnectionStrings.TopUpsCatalogs)
                .AddSqlServer(configuration.GetConnectionString(AppConstants.ConnectionStrings.TopUpsTransac), name: AppConstants.ConnectionStrings.TopUpsTransac);
        }
    }
}

