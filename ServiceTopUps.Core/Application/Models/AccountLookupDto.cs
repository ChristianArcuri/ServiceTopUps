using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class AccountLookupDto : DingResponse
	{
		public string CountryIso { get; set; }
		public IEnumerable<AccountLookup> Items { get; set; }

	}

	public class AccountLookup
	{
		public string ProviderCode { get; set; }
		public string RegionCode { get; set; }
	}
}

