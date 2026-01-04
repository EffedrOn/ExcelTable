// ExcelApp/Calculator.cs
namespace ExcelApp;

public class Calculator
{
    private static readonly Dictionary<string, Func<int, int, int>> Operations = 
        new Dictionary<string, Func<int, int, int>>
    {
        { "+", (x, y) => x + y },
        { "-", (x, y) => x - y },
        { "*", (x, y) => x * y },
        { "/", (x, y) => y != 0 ? x / y : throw new DivideByZeroException("Division by zero") },
    };

    public int Calculate(int left, int right, string op)
    {
        if (Operations.TryGetValue(op, out var func))
        {
            return func(left, right);
        }
        
        throw new ArgumentException($"Invalid operator: {op}");
    }
}