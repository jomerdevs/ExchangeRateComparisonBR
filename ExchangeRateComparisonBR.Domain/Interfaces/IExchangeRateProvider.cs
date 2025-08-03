using ExchangeRateComparisonBR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Domain.Interfaces
{
    public interface IExchangeRateProvider
    {
        Task<ExchangeResult?> GetExchangeRateAsync(string fromCurrency, string toCurrency, decimal amount);
    }
}
