namespace BYT_Ind_1_Task2.Tests;

public class Tests {
    private const double Tolerance = 0.001;

    [Test]
    public void TestAddition()
    {
        var calc = new Calculator(5, 3, '+');
        Assert.That(calc.Execute(), Is.EqualTo(8).Within(Tolerance));
    }

    [Test]
    public void TestSubtraction()
    {
        var calc = new Calculator(10, 4, '-');
        Assert.That(calc.Execute(), Is.EqualTo(6).Within(Tolerance));
    }

    [Test]
    public void TestMultiplication()
    {
        var calc = new Calculator(2.5, 4, '*');
        Assert.That(calc.Execute(), Is.EqualTo(10).Within(Tolerance));
    }

    [Test]
    public void TestDivision()
    {
        var calc = new Calculator(20, 5, '/');
        Assert.That(calc.Execute(), Is.EqualTo(4).Within(Tolerance));
    }

    [Test]
    public void TestDivisionByZero()
    {
        var calc = new Calculator(10, 0, '/');
        Assert.Throws<DivideByZeroException>(() => calc.Execute());
    }

    [Test]
    public void TestInvalidOperation()
    {
        var calc = new Calculator(5, 5, '%');
        Assert.Throws<InvalidOperationException>(() => calc.Execute());
    }

    [Test]
    public void TestNegativeNumbers()
    {
        var calc = new Calculator(-3, -7, '+');
        Assert.That(calc.Execute(), Is.EqualTo(-10).Within(Tolerance));
    }

    [Test]
    public void TestFloatingPointPrecision()
    {
        var calc = new Calculator(0.1, 0.2, '+');
        Assert.That(calc.Execute(), Is.EqualTo(0.3).Within(0.0000000000000001));
    }

    [Test]
    public void TestLargeNumbers()
    {
        var calc = new Calculator(1e10, 1e10, '+');
        Assert.That(calc.Execute(), Is.EqualTo(2e10).Within(Tolerance));
    }

    [Test]
    public void TestSubtractionResultingInNegative()
    {
        var calc = new Calculator(5, 10, '-');
        Assert.That(calc.Execute(), Is.EqualTo(-5).Within(Tolerance));
    }
}