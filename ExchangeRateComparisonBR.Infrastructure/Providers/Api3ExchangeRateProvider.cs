using ExchangeRateComparisonBR.Domain.Entities;
using ExchangeRateComparisonBR.Domain.Interfaces;
using ExchangeRateComparisonBR.Infrastructure.Constants;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static ExchangeRateComparisonBR.Infrastructure.Providers.Api3ExchangeRateProvider.Api3Request;

namespace ExchangeRateComparisonBR.Infrastructure.Providers
{
    public class Api3ExchangeRateProvider : IExchangeRateProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<Api3ExchangeRateProvider> _logger;

        public Api3ExchangeRateProvider(IHttpClientFactory httpClient, ILogger<Api3ExchangeRateProvider> logger)
        {
            _httpClient = httpClient.CreateClient("api_service");
            _logger = logger;
        }

        public async Task<ExchangeResult?> GetExchangeRateAsync(string fromCurrency, string toCurrency, decimal amount)
        {
            Api3Request request = new Api3Request
            {
                exchange = new ExchangeRequest
                {
                    sourceCurrency = fromCurrency,
                    targetCurrency = toCurrency,
                    quantity = amount
                }
            };

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthConstants.Api3Token);

            var httpContent = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            _logger.LogInformation("Sending request to API3: {RequestBody}", request);
            HttpResponseMessage response = await _httpClient.PostAsync("/api3/convert", httpContent);
            if (!response.IsSuccessStatusCode) return null;
            /*var response = await _httpClient.PostAsJsonAsync("/api3/convert", request);
            response.EnsureSuccessStatusCode();*/

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Api3Response>(json);
            //var result = await response.Content.ReadFromJsonAsync<Api3Response>();
            if (result?.data?.total == null)
                return null;

            var rate = Math.Round(result.data.total.Value / amount, 2);

            return new ExchangeResult
            {
                provider = "API3",
                rate = rate,
                totalAmount = result.data.total.Value
            };
        }

        public class Api3Request
        {
            public ExchangeRequest exchange { get; set; }
            public class ExchangeRequest
            {
                public string sourceCurrency { get; set; } = string.Empty;
                public string targetCurrency { get; set; } = string.Empty;
                public decimal quantity { get; set; }
            }
        }

        private class Api3Response
        {
            public int StatusCode { get; set; }
            public string? message { get; set; }
            public DataResponse? data { get; set; }

            public class DataResponse
            {
                public decimal? total { get; set; }
            }
        }
    }
}
