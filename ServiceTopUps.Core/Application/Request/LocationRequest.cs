using System;
namespace ServiceTopUps.Core.Application.Request
{
	public class LocationRequest
	{
		public string? IpAddress { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}

