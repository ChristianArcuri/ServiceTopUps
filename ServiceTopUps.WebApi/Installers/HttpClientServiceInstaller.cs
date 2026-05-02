using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
    public class HttpClientServiceInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            //services.AddHttpClient<IPricingEngineService, PricingEngineService>(nameof(PricingEngineService), provider => {
            //    var httpContext = services.BuildServiceProvider().GetService<IHttpContextAccessor>().HttpContext;
            //    provider.BaseAddress = new Uri($"{configuration["ExternalApis:TopUpsEngine"]}/TopUpsEngine/");
            //});
        }
    }
}
