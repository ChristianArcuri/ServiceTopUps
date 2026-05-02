using System;
namespace ServiceTopUps.Core.Application.Models
{
    public class IdentityServerSettingsForPrivateApiSettings
    {
        public OpenIdConnectOptions OpenIdConnectOptions { get; set; }
    }

    public class OpenIdConnectOptions
    {
        public string Authority { get; set; }
        public string ClaimProperty { get; set; }
        public string ClaimValue { get; set; }
    }
}

