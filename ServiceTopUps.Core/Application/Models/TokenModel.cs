using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class TokenModel
	{
		public string access_token { get; set; }
		public string token_type { get; set; }
		public int expires_in { get; set; }
	}
}

