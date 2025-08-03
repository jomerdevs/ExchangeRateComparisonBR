using ExchangeRateComparisonBR.Application.DTOs;
using ExchangeRateComparisonBR.Application.Services.Implementations;
using ExchangeRateComparisonBR.Domain.Entities;
using ExchangeRateComparisonBR.Domain.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparisonBR.Test.Services
{
    public class ExchangeComparisionServiceTest
    {
        private readonly ExchangeRequestDto _request = new ExchangeRequestDto()
        {
            FromCurrency = "USD",
            ToCurrency = "DOP",
            Amount = 100
        };

        [Fact]
        public async Task CompareRatesAsync_ReturnsHighestAmount_WhenMultipleProvidersSucceed()
        {
            // Arrange
            var provider1 = MockProvider("API1", 5880);
            var provider2 = MockProvider("API2", 5830);
            var provider3 = MockProvider("API3", 5850);

            var service = new ExchangeComparisonService(
                new[] { provider1.Object, provider2.Object, provider3.Object },
                NullLogger<ExchangeComparisonService>.Instance);

            // Act
            var result = await service.CompareRatesAsync(_request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("API1", result.bestProvider);
            Assert.Equal(5880, result.totalAmount);
        }

        [Fact]
        public async Task CompareRatesAsync_IgnoresNullResponses()
        {
            // Arrange
            var provider1 = MockProvider("API1", 5880);
            var provider2 = new Mock<IExchangeRateProvider>();
            provider2.Setup(p => p.GetExchangeRateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>()))
                     .ReturnsAsync((ExchangeResult?)null);

            var service = new ExchangeComparisonService(
                new[] { provider1.Object, provider2.Object },
                NullLogger<ExchangeComparisonService>.Instance);

            // Act
            var result = await service.CompareRatesAsync(_request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("API1", result.bestProvider);
        }

        [Fact]
        public async Task CompareRatesAsync_ReturnsNull_WhenAllProvidersFail()
        {
            // Arrange
            var provider1 = new Mock<IExchangeRateProvider>();
            provider1.Setup(p => p.GetExchangeRateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>()))
                     .ThrowsAsync(new Exception("API1 failed"));

            var provider2 = new Mock<IExchangeRateProvider>();
            provider2.Setup(p => p.GetExchangeRateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>()))
                     .ReturnsAsync((ExchangeResult?)null);

            var service = new ExchangeComparisonService(
                new[] { provider1.Object, provider2.Object },
                NullLogger<ExchangeComparisonService>.Instance);

            // Act
            var result = await service.CompareRatesAsync(_request);

            // Assert
            Assert.Null(result);
        }

        private Mock<IExchangeRateProvider> MockProvider(string name, decimal convertedAmount)
        {
            var mock = new Mock<IExchangeRateProvider>();
            mock.Setup(p => p.GetExchangeRateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal>()))
                .ReturnsAsync(new ExchangeResult
                {
                    provider = name,
                    totalAmount = convertedAmount
                });
            return mock;
        }
    }
}
