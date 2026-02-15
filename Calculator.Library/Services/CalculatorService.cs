using Calculator.Library.Configuration;
using Calculator.Library.Contracts;
using Calculator.Library.Exceptions;
using Calculator.Library.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;

namespace Calculator.Library.Services;

public class CalculatorService(
    IOptions<CalculatorOptions> options,
    ILogger<CalculatorService> logger
) : ICalculatorService
{
    private readonly CalculatorOptions _options = options.Value ?? throw new ArgumentNullException(nameof(options));

    private readonly ILogger<CalculatorService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public CalculationResult Add(double a, double b)
    {
        return Execute(() => a + b, [a, b]);
    }

    public CalculationResult Subtract(double a, double b)
    {
        return Execute(() => a - b, [a, b]);
    }

    public CalculationResult Multiply(double a, double b)
    {
        return Execute(() => a * b, [a, b]);
    }

    public CalculationResult Divide(double a, double b)
    {
        return Execute(
            () => a / b,
            [a, b],
            args =>
            {
                if (args[1] == 0) // b == 0
                    throw CalculationException.DivisionByZero();
            });
    }

    public CalculationResult Power(double baseValue, double exponent)
    {
        return Execute(
            () => Math.Pow(baseValue, exponent),
            [baseValue, exponent],
            args =>
            {
                if (args[0] == 0 && args[1] < 0)
                    throw CalculationException.ZeroToTheNegativePower();
            });
    }

    public CalculationResult SquareRoot(double value)
    {
        return Execute(
            () => Math.Sqrt(value),
            [value],
            args =>
            {
                if (args[0] < 0)
                    throw CalculationException.SquareRootFromNegativeNumber();
            });
    }

    private CalculationResult Execute(
        Func<double> operation,
        double[] args,
        Action<double[]>? preValidation = null,
        [CallerMemberName] string caller = "Unknown")
    {
        try
        {
            preValidation?.Invoke(args);
            ValidateInput(args);

            double result = operation();
            ValidateResult(result);
            double roundedResult = Math.Round(result, _options.Precision);

            _logger.LogInformation("Access operation {Caller} with arguments: {Arguments}.",
                caller, args);

            return new CalculationResult(roundedResult);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Fail operation {Caller} with arguments: {Arguments}.",
                caller, args);

            throw;
        }
    }

    private static void ValidateInput(double[] values)
    {
        if (values.Any(x => double.IsNaN(x) || double.IsInfinity(x)))
            throw CalculationException.InvalidNumber();
    }

    private void ValidateResult(double result)
    {
        if (Math.Abs(result) > _options.MaxValue)
            throw CalculationException.MaximumValueExceeded();

        if (result < 0 && !_options.AllowNegativeResults)
            throw CalculationException.NegativeResult();
    }
}