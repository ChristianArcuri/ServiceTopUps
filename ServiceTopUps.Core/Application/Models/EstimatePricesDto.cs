using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.Models
{
    public class EstimatePricesDto : DingResponse
    {
        public List<PriceItem> Items { get; set; }
    }

    public class PriceItem : DingResponse
    {
        public string SkuCode { get; set; }
        public string BatchItemRef { get; set; }
        public Price Price { get; set; }
    }
}
