using Intermex.Online.Common.Services.Definitions.Contracts;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockMessageQueueSender : IMessageQueueSender
    {
        public List<dynamic> queue;

        public MockMessageQueueSender()
        {
            queue = new List<dynamic>();
        }

        public Task SendAsync<T>(T item)
        {
            queue.Add(item);
            return Task.FromResult(0);
        }
    }

    public class MockNotificationQueueService : MockMessageQueueSender, INotificationMessageQueueSender
    {

    }
}
