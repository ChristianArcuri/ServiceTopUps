using System;
using ServiceTopUps.Core.Application.DataAccess.Connections;
using ServiceTopUps.Persistence.Connections;
using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
    public class ConnectionsInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IWiresearchConnection>(provider => new WiresearchConnection(configuration.GetConnectionString("WireSearch")));
            services.AddScoped<IWireTransacConnection>(provider => new WireTransacConnection(configuration.GetConnectionString("WireTransac")));
            services.AddScoped<ITopUpsTransactionalConnection>(provider => new TopUpsTransactionalConnection(configuration.GetConnectionString("TopUpsTransac")));
            services.AddScoped<ITopUpsCatalogsConnection>(provider => new TopUpsCatalogsConnection(configuration.GetConnectionString("TopUpsCatalogs")));
            services.AddScoped<IWireSecurityConnection>(provider => new WireSecurityConnection(configuration.GetConnectionString("WireSecurity")));
        }
    }
}

