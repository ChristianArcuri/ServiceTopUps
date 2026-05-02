using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceTopUps.Core.Application.Exceptions
{
    public class BusinessException : Exception
    {
        public BusinessException()
          : base() { }

        public BusinessException(string message)
            : base(message) { }

        public BusinessException(string message, Exception innerException)
            : base(message, innerException) { }


        public BusinessException(string result, string code, string logMessage, string userMessage)
        {
            Result = result;
            Code = code;
            LogMessage = logMessage;
            UserMessage = userMessage;
        }

        public string Result { get; set; }
        public string Code { get; set; }
        public string LogMessage { get; set; }
        public string UserMessage { get; set; }
        public Dictionary<string, string> ExtraData { get; } = new Dictionary<string, string>();
    }
}
