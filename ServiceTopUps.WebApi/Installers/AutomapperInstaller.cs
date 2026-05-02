using ServiceTopUps.Core.Application.Mappings;
using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
    public class AutomapperInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(typeof(TopUpsReceiptModelMappings));
            services.AddAutoMapper(typeof(ProductMappings));
            services.AddAutoMapper(typeof(SaveTransferModelMappings));
            services.AddAutoMapper(typeof(PricingMappings));
        }
    }
}
