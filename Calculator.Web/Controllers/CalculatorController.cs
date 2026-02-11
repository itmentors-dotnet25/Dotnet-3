using Calculator.Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Web.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly ICalculatorService _calculator;

        public CalculatorController(ICalculatorService calculator)
        {
            _calculator = calculator;
        }

        public IActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Calculate(double a, double b, string operation)
        {
            try
            {
                var result = operation switch
                {
                    "add" => _calculator.Add(a, b).Value,
                    "sub" => _calculator.Subtract(a, b).Value,
                    "mul" => _calculator.Multiply(a, b).Value,
                    "div" => _calculator.Divide(a, b).Value,
                    "pow" => _calculator.Power(a, b).Value,
                    "sqrt" => _calculator.SquareRoot(a).Value,
                    _ => 0
                };

                ViewBag.Result = result;
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View("Index");
        }
    }
}