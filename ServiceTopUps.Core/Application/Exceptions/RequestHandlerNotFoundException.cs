using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceTopUps.Core.Application.Exceptions
{
    public class RequestHandlerNotFoundException : Exception
    {
        public RequestHandlerNotFoundException(string requestName) : base($"Request Handler Not Found:{requestName}")
        {

        }
    }
}
