using Calculator.Library.Configuration;
using Calculator.Library.Exceptions;
using Calculator.Library.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Calculation.Library.Tests
{
    public class CalculatorServiceTests
    {
        private static CalculatorService CreateService(CalculatorOptions options)
        {
            var optionsWrapper = Options.Create(options);
            var loggerMock = new Mock<ILogger<CalculatorService>>();

            return new CalculatorService(optionsWrapper, loggerMock.Object);
            /*
                Stub — возвращает фиксированные значения 
                Mock — проверяет вызовы методов
                Spy — записывает взаимодействия
                Fake — упрощённая реализация (например, in-memory DB) */
        }

        [Fact]
        public void Add_ReturnsCorrectResult()
        {
            var service = CreateService(new CalculatorOptions
            {
                MaxValue = 100,
                Precision = 2,
                AllowNegativeResults = true
            });
            
            var result = service.Add(2, 3);
            Assert.Equal(5, result.Value);
        }

        [Fact]
        public void SquareRoot_ReturnsCorrectResult()
        {
            var service = CreateService(new CalculatorOptions
            {
                MaxValue = 100,
                Precision = 2,
                AllowNegativeResults = true
            });

            var result = service.SquareRoot(16);

            Assert.Equal(4, result.Value);
        }

        [Fact]
        public void DivideByZero_ThrowsCalculationException()
        {
            var service = CreateService(new CalculatorOptions
            {
                MaxValue = 100,
                Precision = 2,
                AllowNegativeResults = true
            });

            Assert.Throws<CalculationException>(() => service.Divide(10, 0));
        }

        [Fact]
        public void MultiplyResultExceedsMaxValue_ThrowsCalculationException()
        {
            var service = CreateService(new CalculatorOptions
            {
                MaxValue = 10,
                Precision = 2,
                AllowNegativeResults = true
            });

            Assert.Throws<CalculationException>(() => service.Multiply(5, 5));
        }

        [Fact]
        public void SubtractNegativeResultNotAllowed_ThrowsCalculationException()
        {
            var service = CreateService(new CalculatorOptions
            {
                MaxValue = 100,
                Precision = 2,
                AllowNegativeResults = false
            });

            Assert.Throws<CalculationException>(() => service.Subtract(2, 5));
        }

        [Fact]
        public void Power_ReturnsRoundedResult()
        {
            var service = CreateService(new CalculatorOptions
            {
                MaxValue = 1000,
                Precision = 2,
                AllowNegativeResults = true
            });

            var result = service.Power(2, 3);

            Assert.Equal(8, result.Value);
        }
    }
}
