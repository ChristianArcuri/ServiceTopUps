using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Infraestructure;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Infrastructure;
using ServiceTopUps.WebApi.Installers.Contracts;
using LaunchDarkly.Sdk.Server;

namespace ServiceTopUps.WebApi.Installers
{
    public class ServicesInstaller : IInstaller
    {
        public void InstallService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ILoggerService>(provider => new SerilogLoggerService(configuration["ApplicationInsights:InstrumentationKey"]));
            services.AddScoped<ServiceFactory>(p => p.GetService);
            services.AddScoped<IRequestDispatcher, RequestDispatcher>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<ITopUpsService, DingService>();
            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<IPartnerAndChannelService, PartnerAndChannelService>();
            services.AddScoped<IWebApiMessagesService, WebApiMessagesService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IConfigParamService, ConfigParamService>();
            services.AddScoped<Core.Application.Infraestructure.IEmailService, SendgridService>();

            services.AddSingleton(provider => new LdClient(configuration["LaunchDarklySettings:SdkKey"]));
            services.AddSingleton<IFeatureFlagService, LaunchDarklyService>();
        }
    }
}
