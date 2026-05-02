using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Use_Cases;
using ServiceTopUps.Core.Application.Use_Cases.EstimatePrices;
using ServiceTopUps.Infrastructure;
using ServiceTopUps.WebApi.Installers.Contracts;
using System.Reflection;

namespace ServiceTopUps.WebApi.Installers
{
    public class HandlersInstallers : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<RequestDispatcher>();
            services.AddRequestHandlers(typeof(ProvidersQueryHandler).GetTypeInfo().Assembly);
            services.AddRequestHandlers(typeof(ProductsQueryHandler).GetTypeInfo().Assembly);
            services.AddRequestHandlers(typeof(EstimatePricesQueryHandler).GetTypeInfo().Assembly);
        }
    }
}
