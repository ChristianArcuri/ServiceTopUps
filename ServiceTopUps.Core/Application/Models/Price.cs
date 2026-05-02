using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceTopUps.Core.Application.Models
{
    public class Price
    {
        public decimal CustomerFee { get; set; }
        public decimal DistributorFee{ get; set; }
        public decimal ReceiveValue{ get; set; }
        public string ReceiveCurrencyIso{ get; set; }
        public decimal ReceiveValueExcludingTax{ get; set; }
        public decimal TaxRate{ get; set; }
        public decimal SendValue{ get; set; }
        public string SendCurrencyIso{ get; set; }
    }
}
