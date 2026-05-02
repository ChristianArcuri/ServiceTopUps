using System;
namespace ServiceTopUps.Core.Application.Response
{
	public class RefundResponse
	{
        public string Status { get; set; }
        public DateTime SubmitTimeUtc { get; set; }
        public string Id { get; set; }
        public string ReconciliationId { get; set; }
        public ProcessorInformationResponse ProcessorInformation { get; set; }
    }

    public class ProcessorInformationResponse
    {
        public string ApprovalCode { get; set; }

        public string NetworkTransactionId { get; set; }

        public string TransactionId { get; set; }

        public string ResponseCode { get; set; }

        public AvsResponse Avs { get; set; }
    }

    public class AvsResponse
    {
        public string Code { get; set; }

        public string CodeRaw { get; set; }
    }
}

