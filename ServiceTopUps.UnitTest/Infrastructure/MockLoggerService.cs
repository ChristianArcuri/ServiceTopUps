using Intermex.Online.Common.Services.Definitions.Contracts;
using System.Collections.Generic;

namespace ServiceTopUps.UnitTest.Infrastructure
{
    public class MockLoggerService : ILoggerService
    {
        public static List<LogModel> logs = new List<LogModel>();

        public void Error<T>(string message, T value)
        {
            logs.Add(new LogModel(message, value, true));
        }

        public void Information<T>(string message, T value)
        {
            logs.Add(new LogModel(message, value, false, false, true));
        }

        public void Warning<T>(string message, T value)
        {
            logs.Add(new LogModel(message, value, false, true, false));
        }
    }

    public class LogModel
    {
        public LogModel(string message, object value, bool isError = false, bool isWarning = false, bool isInformation = false)
        {
            Message = message;
            this.isError = isError;
            this.isInformation = isInformation;
            this.isWarning = isWarning;
            Value = value;
        }
        public string Message { private set; get; }

        public object Value { private set; get; }

        public bool isError { private set; get; }

        public bool isWarning { private set; get; }

        public bool isInformation { private set; get; }
    }
}
