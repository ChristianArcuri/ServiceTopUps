using System;
using System.Net;
using ServiceTopUps.Core.Application.Request;
using Microsoft.Extensions.Primitives;

namespace ServiceTopUps.WebApi.Extensions
{
    public static class RequestExtensions
    {
        static List<string> LocalIpAddress = new List<string>() { "::1" };

        public static string GetLocalIPAddress()
        {
            string externalip = new WebClient().DownloadString("http://icanhazip.com");
            return externalip.Replace("\n", "").Replace("\r", "");
        }

        public static string GetRequestIpAddress(this HttpContext httpContext, bool useLocalIp = false)
        {
            var forwardedFor = httpContext.Request.Headers["X-Forwarded-For"];
            string ipAddress = httpContext.Connection.RemoteIpAddress.ToString();
            if (forwardedFor.Any())
            {
                var xForwarHeader = forwardedFor.First();
                if (xForwarHeader.Contains(","))
                    ipAddress = xForwarHeader.Split(",")[0].ToString();
            }

            return string.IsNullOrWhiteSpace(ipAddress) || (useLocalIp && LocalIpAddress.Contains(ipAddress)) ? GetLocalIPAddress() : ipAddress;
        }
        public static bool GetBooleanHeader(this HttpContext context, string headerName)
        {
            if (context.Request.Headers.TryGetValue(headerName, out var headerValue))
            {
                if (bool.TryParse(headerValue.ToString(), out bool result))
                {
                    return result;
                }
            }
            return false;
        }
        public static void SetSkipThirdPartyServicesFromHeaders(this SkipHeaderRequest request, HttpRequest httpRequest)
        {
            StringValues stringValues = httpRequest.Headers["SkipThirdPartyServices"];
            if (stringValues.Any())
            {
                _ = bool.TryParse(stringValues.First(), out bool skipThirdPartyServices);
                request.SetSkipThirdPartyServices(skipThirdPartyServices);
            }
        }
    }
}

