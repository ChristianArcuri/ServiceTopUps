using Microsoft.AspNetCore.Authorization;

namespace ServiceTopUps.WebApi.Authorization
{
    public class HealthCheckKeyRequirement : IAuthorizationRequirement { }

    public class HealthCheckKeyHandler : AuthorizationHandler<HealthCheckKeyRequirement>
    {
        private readonly Dictionary<string, string> _healthCheckKeys;

        public HealthCheckKeyHandler(Dictionary<string, string> healthCheckKeys)
        {
            _healthCheckKeys = healthCheckKeys;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HealthCheckKeyRequirement requirement)
        {
            var httpContext = context.Resource as HttpContext;
            if (httpContext != null)
            {
                if (!httpContext.Request.Query.TryGetValue("key", out var key) ||
                    !httpContext.Request.Query.TryGetValue("value", out var value) ||
                    string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
                {
                    return Task.CompletedTask;
                }

                if (_healthCheckKeys.ContainsKey(key) && _healthCheckKeys[key] == value)
                {
                    context.Succeed(requirement);
                }
            }
            return Task.CompletedTask;
        }
    }
}

