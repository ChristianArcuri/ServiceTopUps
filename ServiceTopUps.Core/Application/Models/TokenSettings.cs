using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class TokenSettings
	{
        public string Domain { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string Audience { get; set; }
        public string GrantType { get; set; }
    }
}

