using System;

namespace ServiceTopUps.Core.Application.Exceptions
{
    public class StoredProcedureException : Exception
    {
        public string ErrorCode { get; set; }

        public StoredProcedureException(string message) : base(message)
        {

        }
    }
}
