using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Domain.Entities
{
    public class ExchangeResult
    {
        public string provider { get; set; } = string.Empty;
        public decimal? rate { get; set; }
        public decimal totalAmount { get; set; }
    }
}
