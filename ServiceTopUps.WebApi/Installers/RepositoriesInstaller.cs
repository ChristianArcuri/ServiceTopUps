using ServiceTopUps.Core.Application.DataAccess;
using ServiceTopUps.Core.Application.DataAccess.TopUps;
using ServiceTopUps.Core.Application.DataAccess.Wiresearch;
using ServiceTopUps.Core.Application.DataAccess.WireSecurity;
using ServiceTopUps.Core.Application.DataAccess.WireTransac;
using ServiceTopUps.Persistence;
using ServiceTopUps.Persistence.Repositories.TopUps;
using ServiceTopUps.Persistence.Repositories.Wiresearch;
using ServiceTopUps.Persistence.Repositories.WireSecurity;
using ServiceTopUps.Persistence.Repositories.WireTransac;
using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
    public class RepositoriesInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ISwitchChannelRepository, SwitchChannelRepository>();
            services.AddScoped<IWebAgentPartnerRepository, WebAgentPartnerRepository>();
            services.AddScoped<IWebApiMessageRepository, WebApiMessageRepository>();
            services.AddScoped<IAgenciesRepository, AgenciesRepository>();
            services.AddScoped<IReceiversRepository, ReceiverRepository>();
            services.AddScoped<IProvidersRepository, ProvidersRepository>();
            services.AddScoped<IProductsRepository, ProductsRepository>();
            services.AddScoped<ICountriesRepository, CountriesRepository>();
            services.AddScoped<ITransactionsRepository, TransactionsRepository>();
            services.AddScoped<IConfigParamRepository, ConfigParamRepository>();
            services.AddScoped<IRecipientsRepository, RecipientsRepository>();
            services.AddScoped<ISendersRepository, SendersRepository>();
            services.AddScoped<IUserPaymentMethodInfoRepository, UserPaymentMethodInfoRepository>();
            services.AddScoped<IWebAgentUsersRepository, WebAgentUsersRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

        }
    }
}
