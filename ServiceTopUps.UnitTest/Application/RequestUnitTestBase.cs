using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public abstract class RequestUnitTestBase
    {
        protected ServiceCollection services;

        public RequestUnitTestBase()
        {
            services = new ServiceCollection();
            services.AddScoped<Online.Common.Services.Definitions.Contracts.ILoggerService, MockLoggerService>();
            services.AddScoped<ServiceFactory>(p => p.GetService);

        }

        protected RequestDispatcher GetRequestDistpacherWithRegisteredHandler<TRequest, TResponse>(IRequestHandler<TRequest, TResponse> handler) where TRequest : IRequest<TResponse>
        {
            services.AddScoped(handler.GetType());
            var servicesProvider = services.BuildServiceProvider();
            var serviceFactory = servicesProvider.GetService<ServiceFactory>();
            var requestDispatcher = new RequestDispatcher(serviceFactory, false);
            if (!requestDispatcher.ContainsRequestHandler(handler))
                requestDispatcher.AddRequestHandler(handler);
            return requestDispatcher;
        }

        protected void AssertValidationErrors(RequestValidationException valEx, IEnumerable<KeyValuePair<string, string>> assertValErrors)
        {
            foreach (var valError in assertValErrors)
            {
                Assert.True(valEx.Errors.ContainsKey(valError.Key));
                Assert.NotEmpty(valEx.Errors[valError.Key]);
                Assert.Equal(valError.Value, valEx.Errors[valError.Key].First());
            }
        }

    }
}
