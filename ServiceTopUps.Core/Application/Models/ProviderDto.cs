using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.Models
{
    public class ProviderDto
    {
        public string ProviderCode { get; set; }
        public string CountryIso {  get; set; }
        public string Name { get; set; }
        public string ValidationRegex { get; set; }
        public string CustomerCareNumber { get; set; }
        public List<string> RegionCodes {  get; set; }
        public List<string> PaymentTypes { get; set; }
        public string LogoUrl { get; set; }
    }
}
