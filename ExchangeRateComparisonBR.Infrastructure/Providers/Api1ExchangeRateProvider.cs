using ExchangeRateComparisonBR.Domain.Entities;
using ExchangeRateComparisonBR.Domain.Interfaces;
using ExchangeRateComparisonBR.Infrastructure.Constants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Infrastructure.Providers
{
    public class Api1ExchangeRateProvider : IExchangeRateProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<Api1ExchangeRateProvider> _logger;
        private readonly IConfiguration _config;

        public Api1ExchangeRateProvider(IHttpClientFactory httpClient, ILogger<Api1ExchangeRateProvider> logger,
            IConfiguration config)
        {
            _httpClient = httpClient.CreateClient("api_service");
            _logger = logger;
            _config = config;
        }

        public async Task<ExchangeResult?> GetExchangeRateAsync(string fromCurrency, string toCurrency, decimal amount)
        {
            Api1Request requestBody = new Api1Request
            {
                from = fromCurrency,
                to = toCurrency,
                value = amount
            };

            var httpContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Add("X-API-Key", AuthConstants.Api1Key);

            _logger.LogInformation("Sending request to API1: {RequestBody}", requestBody);
            HttpResponseMessage response = await _httpClient.PostAsync("/api1/convert", httpContent);
            if(!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<Api1Response>(json);
            if (data == null)
                return null;

            var roundedAmount = Math.Round(amount * data.rate, 2);

            return new ExchangeResult
            {
                provider = "API1",
                rate = data.rate,
                totalAmount = roundedAmount
            };
        }

        public class Api1Request
        {
            public string from { get; set; } = string.Empty;
            public string to { get; set; } = string.Empty;
            public decimal value { get; set; }
        }

        private class Api1Response
        {
            public decimal rate { get; set; }
        }
    }
}
