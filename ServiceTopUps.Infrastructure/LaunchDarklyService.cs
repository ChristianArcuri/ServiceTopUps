using System;
using Intermex.Online.Common.Services.Definitions.Utilities;
using ServiceTopUps.Core.Application.Infraestructure;
using Microsoft.ApplicationInsights;
using System.Net.Sockets;
using ServiceTopUps.Core.Application.Models;
using LaunchDarkly.Sdk.Server;
using LaunchDarkly.Sdk;

namespace ServiceTopUps.Infrastructure
{
    public class LaunchDarklyService : IFeatureFlagService
    {
        private readonly TelemetryClient _telemetry;
        private readonly LaunchDarklySettings _launchDarklySettings;
        private readonly LdClient _ldClient;
        private readonly User _user;

        public LaunchDarklyService(LaunchDarklySettings launchDarklySettings, LdClient client, TelemetryClient telemetry)
        {
            _telemetry = Check.NotNull(telemetry);
            _launchDarklySettings = Check.NotNull(launchDarklySettings);
            _ldClient = Check.NotNull(client);
            _user = User.Builder(_launchDarklySettings.SdkKey)
                .Name("System")
                .Build();
        }

        public bool CheckFlag(string flag)
        {
            try
            {
                if (!_ldClient.Initialized)
                    return false;

                return _ldClient.BoolVariation(flag, _user, false);
            }
            catch (System.Exception ex)
            {
                var dic = new Dictionary<string, string>
                {
                    { "request", flag},
                    { "error", ex.Message }
                };
                _telemetry.TrackException(ex, dic);

                return false;
            }
        }
        public async Task<bool> IsOnline()
        {
            try
            {
                return !_ldClient.IsOffline() && _ldClient.Initialized;
            }
            catch (System.Exception)
            {
                return false;
            }
        }
    }
}

