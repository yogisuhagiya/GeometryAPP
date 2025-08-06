using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shapes;

[TestClass]
public class SquareTests
{
    [TestMethod]
    public void TestArea()
    {
        // Arrange
        var square = new Square(5);
        // Act
        var result = square.CalculateArea();
        // Assert
        Assert.AreEqual(25, result);
    }

    [TestMethod]
    public void TestPerimeter()
    {
        var square = new Square(5);
        Assert.AreEqual(20, square.CalculatePerimeter());
    }
}