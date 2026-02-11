using Calculator.Library.Configuration;
using Calculator.Library.Exceptions;
using Calculator.Library.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Calculator.Library.Services
{
    public class CalculatorService : ICalculatorService
    {
        private readonly CalculatorOptions _options;
        private readonly ILogger<CalculatorService> _logger;

        public CalculatorService(IOptions<CalculatorOptions> options, ILogger<CalculatorService> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public CalculationResult Add(double a, double b)
        {
            _logger.LogInformation(" + : {A} + {B}", a, b);
            return Calculate(a + b);
        }

        public CalculationResult Subtract(double a, double b)
        {
            _logger.LogInformation(" - : {A} - {B}", a, b);
            return Calculate(a - b);
        }

        public CalculationResult Multiply(double a, double b)
        {
            _logger.LogInformation(" * : {A} * {B}", a, b);
            return Calculate(a * b);
        }

        public CalculationResult Divide(double a, double b)
        {
            _logger.LogInformation(" / : {A} / {B}", a, b);

            if (b == 0)
            {
                _logger.LogError("Деление на ноль");
                throw new CalculationException("Деление на ноль не допускается");
            }

            return Calculate(a / b);
        }

        private CalculationResult Calculate(double value)
        {
            Validate(value);

            var roundedValue = Math.Round(value, _options.Precision);

            return new CalculationResult
            {
                Value = roundedValue
            };
        }

        private void Validate(double value)
        {
            if (Math.Abs(value) > _options.MaxValue)
            {
                _logger.LogError("Значение превышает MaxValue: {Value}", value);
                throw new CalculationException("Результат превышает максимально допустимое значение");
            }

            if (!_options.AllowNegativeResults && value < 0)
            {
                _logger.LogError("Отрицательный результат не допускается: {Value}", value);
                throw new CalculationException("Отрицательные результаты не допускаются");
            }
        }
        
        public CalculationResult Power(double a, double b)
        {
            _logger.LogInformation(" ^ : {A} ^ {B}", a, b);

            var result = Math.Pow(a, b);
            return Calculate(result);
        }

        public CalculationResult SquareRoot(double a)
        {
            _logger.LogInformation(" sqrt : sqrt({A})", a);

            if (a < 0)
            {
                _logger.LogError("Квадратный корень из отрицательного числа: {A}", a);
                throw new CalculationException("Не удается вычислить квадратный корень из отрицательного числа.");
            }

            var result = Math.Sqrt(a);
            return Calculate(result);
        }
    }
}
