using System;
using ServiceTopUps.Core.Application.Models;

namespace ServiceTopUps.Core.Application.Response
{
	public class TransactionQueryResponse : TopUpsDetailModel
	{
		public ReceiptPromoCodeModel Promotion { get; set; }
	}
}

