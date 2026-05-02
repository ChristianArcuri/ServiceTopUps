using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class SendTransferDto : DingResponse
	{
		public TransferRecord TransferRecord { get; set; }
	}
}

