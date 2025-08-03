using ExchangeRateComparisonBR.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Application.Services.Contracts
{
    public interface IExchangeComparisonService
    {
        Task<BestExchangeResultDto?> CompareRatesAsync(ExchangeRequestDto request);
    }
}
