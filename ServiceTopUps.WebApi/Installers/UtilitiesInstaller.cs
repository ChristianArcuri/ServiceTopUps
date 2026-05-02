using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
    public class UtilitiesInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddApplicationInsightsTelemetry();
            //services.AddSingleton(provider => configuration.GetSection("AuthenticationSettings").Get<AuthenticationSettings>());
            //services.AddSingleton(provider => configuration.GetSection("ConnectionStrings").Get<ConnectionStringsModel>());
            //services.AddSingleton(provider => configuration.GetSection("CyberSourceSettings").Get<CyberSourceSettings>());
            //services.AddSingleton(provider => configuration.GetSection("ExternalApis").Get<ExternalApis>());
        }
    }
}
