using ExchangeRateComparisonBR.Application.DTOs;
using ExchangeRateComparisonBR.Application.Services.Contracts;
using ExchangeRateComparisonBR.Domain.Entities;
using ExchangeRateComparisonBR.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Application.Services.Implementations
{
    public class ExchangeComparisonService : IExchangeComparisonService
    {
        private readonly IEnumerable<IExchangeRateProvider> _providers;
        private readonly ILogger<ExchangeComparisonService> _logger;

        public ExchangeComparisonService(IEnumerable<IExchangeRateProvider> providers, ILogger<ExchangeComparisonService> logger)
        {
            _providers = providers;
            _logger = logger;       
        }

        public async Task<BestExchangeResultDto?> CompareRatesAsync(ExchangeRequestDto request)
        {
            var tasks = _providers.Select(p => SafeGetRate(p, request));
            var results = await Task.WhenAll(tasks);

            var validResults = results.Where(r => r != null).Cast<ExchangeResult>().ToList();

            if (!validResults.Any())
            {
                _logger.LogWarning("No valid exchange rates retrieved.");
                return null;
            }

            List<ApiRates> apiRatesList = validResults.Select(r => new ApiRates
            {
                api = r.provider,
                rate = r.rate
            }).ToList();

            _logger.LogInformation("Retrieved {Count} valid exchange rates, values: {Results}", validResults.Count, validResults);
            var best = validResults.OrderByDescending(r => r.totalAmount).First();
            _logger.LogInformation("Best exchange rate found: {BestProvider} with amount {TotalAmount}", best.provider, best.totalAmount);

            return new BestExchangeResultDto
            {
                bestProvider = best.provider,
                bestRate = best.rate,
                totalAmount = best.totalAmount,
                apiRates = apiRatesList
            };
        }

        private async Task<ExchangeResult?> SafeGetRate(IExchangeRateProvider provider, ExchangeRequestDto request)
        {
            try
            {
                return await provider.GetExchangeRateAsync(request.FromCurrency, request.ToCurrency, request.Amount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching exchange rate from provider {Provider}", provider.GetType().Name);
                return null;
            }
        }
    }
}
