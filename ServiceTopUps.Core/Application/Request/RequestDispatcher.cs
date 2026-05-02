using Intermex.Online.Common.Services.Definitions.Contracts;
using ServiceTopUps.Core.Application.Exceptions;
using ServiceTopUps.Core.Application.Extensions;
using ServiceTopUps.Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.Request
{
    public class RequestDispatcher : IRequestDispatcher
    {
        private readonly ServiceFactory serviceFactory;
        private static readonly ConcurrentDictionary<Type, Type> requestHandlers = new ConcurrentDictionary<Type, Type>();
        private readonly Stopwatch timer;

        public RequestDispatcher(ServiceFactory serviceFactory, bool loadRequestFromAssembly = true)
        {
            this.serviceFactory = serviceFactory;
            timer = new Stopwatch();
            if (loadRequestFromAssembly)
                this.LoadRequestHandlersFromAssembly();
        }

        public async Task<TResponse> Send<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest<TResponse>
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var logger = this.serviceFactory.GetInstance<ILoggerService>();

            var requestType = request.GetType();
            var requestName = requestType.Name;
            var requestJson = JsonConvert.SerializeObject(request);

            logger.Information($"Application Request: {requestType} {requestJson}", requestJson);

            var handler = this.GetHandlerByRequest<TRequest, TResponse>(requestType, requestName);

            try
            {
                timer.Start();
                var response = await handler.Handle(request, serviceFactory, cancellationToken);
                timer.Stop();

                if (timer.ElapsedMilliseconds > 500)
                    logger.Warning($"Application Long Running Request: {requestName} ({timer.ElapsedMilliseconds} milliseconds) {request}", request);

                return response;
            }
            catch (Exception ex)
            {
                logger.LogRequestException(request, ex);
                throw ex;
            }
        }

        private IRequestHandler<TRequest, TResponse> GetHandlerByRequest<TRequest, TResponse>(Type requestType, String requestName) where TRequest : IRequest<TResponse>
        {
            Type handlerType;
            if (!requestHandlers.TryGetValue(requestType, out handlerType))
                throw new RequestHandlerNotFoundException(requestName);

            var handler = serviceFactory.GetInstance(handlerType);
            if (handler == null)
                throw new InvalidOperationException($"Handler was not found for request of type {requestName}. Register your handlers with the container/service factory.");
            return handler as IRequestHandler<TRequest, TResponse>;
        }

        private void LoadRequestHandlersFromAssembly()
        {
            if (requestHandlers.Any())
                return;
            var requestType = typeof(IRequest<>);
            var allTypes = Assembly.GetAssembly(requestType).GetTypes();
            var requestTypes = requestType.GetImplementedInterfacesFromTypes(allTypes);
            var handlersType = typeof(IRequestHandler<,>);
            var handlers = handlersType.GetImplementedInterfacesFromTypes(allTypes);
            foreach (var req in requestTypes)
            {
                var reqHandler = handlers.Where(h => h.GetInterfaces()[0].GetGenericArguments()[0] == req).FirstOrDefault();
                if (reqHandler != null)
                    requestHandlers.TryAdd(req, reqHandler);
            }
        }

        public void AddRequestHandler<TRequest, TResponse>(IRequestHandler<TRequest, TResponse> handler) where TRequest : IRequest<TResponse>
        {
            if (handler == null)
                throw new ArgumentException("handler");

            var requestType = typeof(TRequest);

            requestHandlers.GetOrAdd(requestType, handler.GetType());
        }

        public bool ContainsRequestHandler<TRequest, TResponse>(IRequestHandler<TRequest, TResponse> handler) where TRequest : IRequest<TResponse>
        {
            if (handler == null)
                throw new ArgumentException("handler");
            var requestType = typeof(TRequest);
            return requestHandlers.ContainsKey(requestType);
        }

    }
}
