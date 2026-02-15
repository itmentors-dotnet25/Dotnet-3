using Calculator.Library.Configuration;
using Calculator.Library.Exceptions;
using Calculator.Library.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Calculator.Library.Tests;

public class CalculationServiceTest
{
    [Fact]
    public void Add_WithValidNumbers_ReturnsCorrectResult()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, true);

        // Act
        var result = calculatorService.Add(2.567, 3.141);

        // Assert
        Assert.Equal(5.71, result.Value);
    }

    [Fact]
    public void Add_WithNegativeResultAndNotAllowed_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.Add(2, -5));
        Assert.Contains("Negative results are not allowed", ex.Message);
    }

    [Fact]
    public void Subtract_WithValidNumbers_ReturnsCorrectResult()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, true);

        // Act
        var result = calculatorService.Subtract(2.567, 3.141);

        // Assert
        Assert.Equal(-0.57, result.Value);
    }

    [Fact]
    public void Subtract_WithNegativeResultAndNotAllowed_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.Subtract(2, 5));
        Assert.Contains("Negative results are not allowed", ex.Message);
    }

    [Fact]
    public void Multiply_WithValidNumbers_ReturnsCorrectResult()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, true);

        // Act
        var result = calculatorService.Multiply(2.567, 3.141);

        // Assert
        Assert.Equal(8.06, result.Value);
    }

    [Fact]
    public void Multiply_WithNegativeResultAndNotAllowed_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.Multiply(2, -5));
        Assert.Contains("Negative results are not allowed", ex.Message);
    }

    [Fact]
    public void Divide_WithValidNumbers_ReturnsCorrectResult()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, true);

        // Act
        var result = calculatorService.Divide(2.567, 2);

        // Assert
        Assert.Equal(1.28, result.Value);
    }

    [Fact]
    public void Divide_WithNegativeResultAndNotAllowed_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.Divide(2, -5));
        Assert.Contains("Negative results are not allowed", ex.Message);
    }

    [Fact]
    public void Divide_WithDivisionByZero_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.Divide(2, 0));
        Assert.Contains("You can't divide by zero", ex.Message);
    }

    [Fact]
    public void Power_WithValidNumbers_ReturnsCorrectResult()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, true);

        // Act
        var result = calculatorService.Power(2.567, 3);

        // Assert
        Assert.Equal(16.92, result.Value);
    }

    [Fact]
    public void Power_WithZeroToTheNegativePower_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.Power(0, -5));
        Assert.Contains("Zero cannot be raised to a negative power", ex.Message);
    }

    [Fact]
    public void SquareRoot_WithValidNumbers_ReturnsCorrectResult()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, true);

        // Act
        var result = calculatorService.SquareRoot(2.567);

        // Assert
        Assert.Equal(1.6, result.Value);
    }

    [Fact]
    public void SquareRoot_WithSquareRootFromNegativeNumber_ShouldThrow()
    {
        var calculatorService = CreateCalculatorServiceWithOptions(
            100, 2, false);

        // Act & Assert
        var ex = Assert.Throws<CalculationException>(() => calculatorService.SquareRoot(-5));
        Assert.Contains("You can't calculate the square root of a negative number", ex.Message);
    }

    private static CalculatorService CreateCalculatorServiceWithOptions(
        double maxValue,
        int precision,
        bool allowNegativeResults)
    {
        var options = Options.Create(new CalculatorOptions
        {
            MaxValue = maxValue,
            Precision = precision,
            AllowNegativeResults = allowNegativeResults
        });

        var loggerMock = new Mock<ILogger<CalculatorService>>();

        return new CalculatorService(options, loggerMock.Object);
    }
}