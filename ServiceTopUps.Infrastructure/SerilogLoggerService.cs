using Intermex.Online.Common.Services.Definitions.Contracts;
using Serilog;

namespace ServiceTopUps.Infrastructure
{
    public class SerilogLoggerService : ILoggerService
    {
        public SerilogLoggerService(String appInsightsKey, String contentRootPath = null)
        {
            Log.Logger = new LoggerConfiguration()
                        .MinimumLevel.Debug()
                        //.WriteTo.RollingFile(contentRootPath + "\\Logs\\RyderGyde-EDVIR-API-{Date}.log", LogEventLevel.Information)
                        .WriteTo.ApplicationInsights(appInsightsKey, TelemetryConverter.Traces)
                        .CreateLogger();

        }

        public SerilogLoggerService(string appInsightsKey)
        {
            Log.Logger = new LoggerConfiguration()
                        .MinimumLevel.Debug()
                        .WriteTo.ApplicationInsights(appInsightsKey, TelemetryConverter.Traces)
                        .CreateLogger();
        }

        public void Error<T>(string message, T value)
        {
            Log.Error<T>(message, value);
        }

        public void Information<T>(string message, T value)
        {
            Log.Information<T>(message, value);
        }

        public void Warning<T>(string message, T value)
        {
            Log.Warning<T>(message, value);
        }
    }
}
