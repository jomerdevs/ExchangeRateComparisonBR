using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Application.DTOs
{
    public class BestExchangeResultDto
    {
        public string bestProvider { get; set; } = string.Empty;
        public decimal? bestRate { get; set; }
        public decimal totalAmount { get; set; }
        public List<ApiRates> apiRates { get; set; } = new List<ApiRates>();
    }

    public class ApiRates
    {
        public string api { get; set; } = string.Empty;
        public decimal? rate { get; set; }
    }
}
