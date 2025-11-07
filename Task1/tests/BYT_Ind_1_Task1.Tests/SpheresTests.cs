using Tut2_s20123;

namespace TestProject1;

public class Tests {
    private const double Tolerance = 0.001;
    
    private const int RadiusSphere = 5;
    private readonly IShape _sphere = new Sphere(RadiusSphere);

    private const int RadiusCylinder = 3;
    private const int Height = 7;
    private readonly IShape _cylinder = new Cylinder(RadiusCylinder, Height);

    private const int Length = 4;
    private const int Width = 8;
    private readonly IShape _rectangle = new Rectangle(Length, Width);

    private const int Side = 4;
    private readonly IShape _cube = new Cube(Side);
    
    // Sphere
    [Test]
    public void TestSphereCalculateArea()
    {
        var expectedArea = 4 * Math.PI * Math.Pow(RadiusSphere, 2);
        Assert.That(_sphere.CalculateArea(), Is.EqualTo(expectedArea).Within(Tolerance));
        Assert.That(_sphere.CalculateArea(), Is.EqualTo(314.159).Within(Tolerance));
    }

    [Test]
    public void TestSphereCalculateVolume()
    {
        var expectedVolume = 4.0 / 3.0 * Math.PI * Math.Pow(RadiusSphere, 3);
        Assert.That(_sphere.CalculateVolume(), Is.EqualTo(expectedVolume).Within(Tolerance));
        Assert.That(_sphere.CalculateVolume(), Is.EqualTo(523.598).Within(Tolerance));
    }

    // Cylinder
    [Test]
    public void TestCylinderCalculateArea()
    {
        var expectedArea = 2 * Math.PI * RadiusCylinder * (RadiusCylinder + Height);
        Assert.That(_cylinder.CalculateArea(), Is.EqualTo(expectedArea).Within(Tolerance));
        Assert.That(_cylinder.CalculateArea(), Is.EqualTo(188.495).Within(Tolerance));
    }

    [Test]
    public void TestCylinderCalculateVolume()
    {
        var expectedVolume = Math.PI * Math.Pow(RadiusCylinder, 2) * Height;
        Assert.That(_cylinder.CalculateVolume(), Is.EqualTo(expectedVolume).Within(Tolerance));
        Assert.That(_cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(Tolerance));
    }

    // Rectangle
    [Test]
    public void TestRectangleCalculateArea()
    {
        var expectedArea = Length * Width;
        Assert.That(_rectangle.CalculateArea(), Is.EqualTo(expectedArea).Within(Tolerance));
        Assert.That(_rectangle.CalculateArea(), Is.EqualTo(32).Within(Tolerance));
    }

    [Test]
    public void TestRectangleCalculateVolume()
    {
        Assert.That(_rectangle.CalculateVolume(), Is.EqualTo(0).Within(Tolerance));
    }
    
    // Cube
    [Test]
    public void TestCubeCalculateArea()
    {
        var expectedArea = 6 * Math.Pow(Side, 2);
        Assert.That(_cube.CalculateArea(), Is.EqualTo(expectedArea).Within(Tolerance));
        Assert.That(_cube.CalculateArea(), Is.EqualTo(96).Within(Tolerance));
    }

    [Test]
    public void TestCubeCalculateVolume()
    {
        var expectedVolume = Math.Pow(Side, 3);
        Assert.That(_cube.CalculateVolume(), Is.EqualTo(expectedVolume).Within(Tolerance));
        Assert.That(_cube.CalculateVolume(), Is.EqualTo(64).Within(Tolerance));
    }
}