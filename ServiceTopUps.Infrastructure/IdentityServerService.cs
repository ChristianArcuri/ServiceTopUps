using Intermex.Online.Common.Services.Definitions.Contracts;
using System.IdentityModel.Tokens.Jwt;

namespace ServiceTopUps.Infrastructure
{
    public class IdentityServerService : IIdentityServerService
    {
        public string GetExpirationTime(string accessToken)
        {
            if (string.IsNullOrEmpty(accessToken)) return null;

            var data = GetClaims(accessToken);
            var expiration = data.ValidTo.ToString();
            return expiration;
        }

        public string GetUserId(string accessToken)
        {
            if (string.IsNullOrEmpty(accessToken)) return null;

            var data = GetClaims(accessToken);
            var sub = data.Claims.FirstOrDefault(i => i.Type == "sub");
            return sub != null ? sub.Value : null;
        }

        public bool IsTrustedDevice(string accessToken)
        {

            if (string.IsNullOrEmpty(accessToken)) return false;

            var data = GetClaims(accessToken);
            var trustedDevice = data.Claims.FirstOrDefault(i => i.Type == "TrustedDevice");
            return trustedDevice != null;
        }

        private JwtSecurityToken GetClaims(string accessToken)
        {
            var stream = accessToken;
            var handler = new JwtSecurityTokenHandler();
            var tokenS = handler.ReadToken(stream) as JwtSecurityToken;
            return tokenS;
        }
    }
}
