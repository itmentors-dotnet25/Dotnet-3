using Calculator.Library.Contracts;
using Calculator.Library.Models;

namespace Calculator;

public class DemoApplication(ICalculatorService calculator)
{
    public void Run()
    {
        // access
        ExecuteExample(() => calculator.Add(2.56789, 3.14159));
        ExecuteExample(() => calculator.Subtract(2.56789, 1.23311));
        ExecuteExample(() => calculator.Multiply(2.56789, 3.14159));
        ExecuteExample(() => calculator.Divide(10, 3));
        ExecuteExample(() => calculator.Power(2.56789, 3.14159));
        ExecuteExample(() => calculator.SquareRoot(16));
        
        // fail
        ExecuteExample(() => calculator.Divide(10, 0));
        ExecuteExample(() => calculator.Power(0, -1));
        ExecuteExample(() => calculator.SquareRoot(-1));
    }

    private static void ExecuteExample(Func<CalculationResult> operation)
    {
        try
        {
            var result = operation();

            Console.WriteLine($"Result: {result.Value}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}