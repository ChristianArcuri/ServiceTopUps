using System;
namespace ServiceTopUps.Core.Entities.TopUps
{
    public class Provider
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string CountryIso { get; set; }
        public string Name { get; set; }
        public string ValidationRegex { get; set; }
        public string CustomerCareNumber { get; set; }
        public string LogoURL { get; set; }
        public string Description { get; set; }
        public bool? IsProcessingTransfers { get; set; }
        public string StatusMessage { get; set; }
        public int SuplierProviderId { get; set; }
    }
}

