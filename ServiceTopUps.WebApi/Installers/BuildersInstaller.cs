using ServiceTopUps.WebApi.Installers.Contracts;

namespace ServiceTopUps.WebApi.Installers
{
    public class BuildersInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            //services.AddScoped<IValidateIntergrityConsistencyModelBuilder, ValidateIntergrityConsistencyModelBuilder>();
            //services.AddScoped<ISaveFoundationModelBuilder, SaveFoundationModelBuilder>();
        }
    }
}
