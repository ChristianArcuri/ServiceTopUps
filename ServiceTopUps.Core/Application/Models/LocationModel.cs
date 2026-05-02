using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class LocationModel
	{
        public string OrigCountryAbbr { get; set; }
        public string OrigCountryName { get; set; }
        public string OrigCountryFlagUrl { get; set; }
        public string OrigCurrencyCode { get; set; }
        public string OrigStateAbbr { get; set; }
        public string StateName { get; set; }
        public bool IsLocationAvailable { get; set; }
        public string Hash { get; set; }
        public string PlaceId { get; set; }
    }
}

