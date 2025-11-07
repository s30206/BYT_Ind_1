using BYT_Ind_1_Task2;

try
{
    Console.WriteLine("Enter value for A:");
    double a = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Enter value for B:");
    double b = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Enter operation (+, -, *, /):");
    char op = Convert.ToChar(Console.ReadLine());

    var calculator = new Calculator(a, b, op);
    double result = calculator.Execute();

    Console.WriteLine($"Result: {a} {op} {b} = {result}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}