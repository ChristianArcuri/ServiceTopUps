using System;
using ServiceTopUps.Core.Application.Request;
using ServiceTopUps.Core.Application.Response;

namespace ServiceTopUps.Core.Application.Infraestructure
{
    public interface IPaymentService
    {
		Task<PaymentResponse> ProcessPaymentAsync(PaymentRequest paymentRequest, int partnerId, int channelId);
        Task<RefundResponse> ProcessRefundAsync(RefundRequest refundRequest, int partnerId, int channelId);
	}
}

