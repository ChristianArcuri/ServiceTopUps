using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.UnitTest.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace ServiceTopUps.UnitTest.Application
{
    public class RequestDispatcherUnitTest : RequestUnitTestBase
    {
        public RequestDispatcherUnitTest() : base()
        {
        }

        [Fact]
        public async void Executing_Simple_Request_Returns_Valid_Message_And_Logs_Info()
        {
            //Arrange
            //Adding Simple Request and Simple Request Handlers
            var reqMessage = "Simple Request";
            var simpleRequest = new SimpleRequest() { Message = reqMessage };
            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new SimpleRequestHandler());

            //Act
            var responseMessage = await requestDispatcher.Send<SimpleRequest, string>(simpleRequest);

            //Assert
            Assert.True(!string.IsNullOrEmpty(responseMessage) && responseMessage == reqMessage);
            //Checking Informaion log entry
            Assert.True(MockLoggerService.logs.FirstOrDefault(l => l.isInformation && l.Message.StartsWith("Application Request:")) != null);
        }

        [Fact]
        public async void Executing_Slow_Request_Logs_Warning()
        {
            //Arrange
            //Adding Slow Request and Slow Request Handler
            var request = new SlowRequest();
            var requestDispatcher = GetRequestDistpacherWithRegisteredHandler(new SlowRequestHandler());

            //Act
            var responseMessage = await requestDispatcher.Send<SlowRequest, string>(request);

            //Assert
            Assert.True(!String.IsNullOrEmpty(responseMessage) && responseMessage.StartsWith("Elapsed Time"));
            //Checking Warning log entry
            Assert.True(MockLoggerService.logs.FirstOrDefault(l => l.isWarning && l.Message.StartsWith("Application Long Running Request:")) != null);
            Assert.True(MockLoggerService.logs.FirstOrDefault(l => l.isInformation && l.Message.StartsWith("Application Request:")) != null);
        }

        [Fact]
        public async void Executing_Request_Without_Registered_Handler_Should_Throw_Invalid_Operation_Exception()
        {
            //Arrange
            var request = new EmptyRequest();
            //Mapping Request with Handler in Dispatcher
            var servicesProvider = services.BuildServiceProvider();
            var serviceFactory = servicesProvider.GetService<ServiceFactory>();
            var requestDispatcher = new RequestDispatcher(serviceFactory);
            requestDispatcher.AddRequestHandler(new EmptyRequestHandler());

            //Act
            try
            {
                var responseMessage = await requestDispatcher.Send<EmptyRequest, string>(request);
            }
            catch (InvalidOperationException ex)
            {
                Assert.StartsWith("Handler was not found for request of type", ex.Message);
            }
        }
    }


    //Simple Request - Happy path
    public class SimpleRequest : IRequest<string>
    {
        public string Message { set; get; }
    }

    public class SimpleRequestHandler : IRequestHandler<SimpleRequest, string>
    {
        public SimpleRequestHandler()
        {
            Console.WriteLine("Test");
        }
        public Task<string> Handle(SimpleRequest request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            return Task.FromResult(request.Message);
        }
    }

    //Slow Request
    public class SlowRequest : IRequest<string>
    {
    }

    public class SlowRequestHandler : IRequestHandler<SlowRequest, string>
    {
        public Task<string> Handle(SlowRequest request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            var time = DateTime.Now;
            Thread.Sleep(700);
            return Task.FromResult($"Elapsed Time (ms): {(DateTime.Now.Subtract(time)).TotalMilliseconds}");
        }
    }

    //Request Without Handler
    public class EmptyRequest : IRequest<string>
    {

    }

    public class EmptyRequestHandler : IRequestHandler<EmptyRequest, string>
    {
        public Task<string> Handle(EmptyRequest request, ServiceFactory serviceFactory, CancellationToken cancellationToken)
        {
            return Task.FromResult("Empty Handler");
        }
    }

}
