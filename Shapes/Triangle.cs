namespace Shapes;

public class Triangle : IShape
{
    private readonly double _sideA, _sideB, _sideC;
    private readonly double _base;
    private readonly double _height;

    public Triangle(double sideA, double sideB, double sideC, double @base, double height)
    {
        _sideA = sideA;
        _sideB = sideB;
        _sideC = sideC;
        _base = @base;
        _height = height;
    }

    public double CalculateArea() => 0.5 * _base * _height;
    public double CalculatePerimeter() => _sideA + _sideB + _sideC;
}