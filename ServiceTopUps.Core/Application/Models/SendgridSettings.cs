using System;
namespace ServiceTopUps.Core.Application.Models
{
	public class SendgridSettings
	{
        public string Username { get; set; }
        public string Key { get; set; }
        public string User { get; set; }
        public string ApiStatusPath { get; set; }
    }
}

