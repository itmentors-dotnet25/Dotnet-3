namespace Calculator.Library.Exceptions;

public class CalculationException(string message) : Exception(message)
{
    public static CalculationException InvalidNumber() =>
        new CalculationException("Parameters must be a finite number");

    public static CalculationException NegativeResult() =>
        new CalculationException("Negative results are not allowed");

    public static CalculationException MaximumValueExceeded() =>
        new CalculationException("Maximum allowed value exceeded");

    public static CalculationException DivisionByZero() =>
        new CalculationException("You can't divide by zero");

    public static CalculationException ZeroToTheNegativePower() =>
        new CalculationException("Zero cannot be raised to a negative power");

    public static CalculationException SquareRootFromNegativeNumber() =>
        new CalculationException("You can't calculate the square root of a negative number");
}