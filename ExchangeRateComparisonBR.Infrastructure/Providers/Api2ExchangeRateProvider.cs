using ExchangeRateComparisonBR.Domain.Entities;
using ExchangeRateComparisonBR.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ExchangeRateComparisonBR.Infrastructure.Providers
{
    public class Api2ExchangeRateProvider : IExchangeRateProvider
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<Api2ExchangeRateProvider> _logger;

        public Api2ExchangeRateProvider(IHttpClientFactory httpClient, ILogger<Api2ExchangeRateProvider> logger)
        {
            _httpClient = httpClient.CreateClient("api_service");
            _logger = logger;
        }

        public async Task<ExchangeResult?> GetExchangeRateAsync(string fromCurrency, string toCurrency, decimal amount)
        {
            var xml = $"""
            <XML>
                <From>{fromCurrency}</From>
                <To>{toCurrency}</To>
                <Amount>{amount}</Amount>
            </XML>
            """;

            var httpContent = new StringContent(xml, Encoding.UTF8, "text/xml");

            var authString = Convert.ToBase64String(Encoding.UTF8.GetBytes("user1:pass2"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authString);

            var response = await _httpClient.PostAsync("api2/convert", httpContent);
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();

            var doc = XDocument.Parse(content);
            var resultElement = doc.Root?.Element("Result");
            

            if (resultElement == null) return null;
            var valueToParse = resultElement?.Value;
            decimal converted = decimal.Parse(valueToParse, CultureInfo.InvariantCulture);
            var rate = Math.Round(converted / amount, 2);

            return new ExchangeResult
            {
                provider = "API2",
                rate = rate,
                totalAmount = Math.Round(converted, 2)
            };

        }
    }
}
