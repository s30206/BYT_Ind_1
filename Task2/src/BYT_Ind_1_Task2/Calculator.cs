namespace BYT_Ind_1_Task2;

public class Calculator(double a, double b, char operation)
{
    private readonly double a = a;
    private readonly double b = b;
    private readonly char operation = operation;
    
    public double Execute()
    {
        return operation switch
        {
            '+' => a + b,
            '-' => a - b,
            '*' => a * b,
            '/' => b == 0 ? throw new DivideByZeroException("Cannot divide by zero.") : a / b,
            _ => throw new InvalidOperationException($"Invalid operation: {operation}")
        };
    }
}