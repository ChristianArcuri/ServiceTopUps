using System;
using System.Text.Json.Serialization;
using Intermex.Online.Common.Services.Definitions.Models;

namespace ServiceTopUps.Core.Application.Request
{
    public class SkipHeaderRequest : RequestBase
    {
        [JsonIgnore]
        private bool SkipThirdPartyServices = false;

        public void SetSkipThirdPartyServices(bool value)
        {
            SkipThirdPartyServices = value;
        }

        public bool GetSkipThirdPartyServices()
        {
            return SkipThirdPartyServices;
        }
    }
}

