using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shapes;

[TestClass]
public class TriangleTests
{
    [TestMethod]
    public void TestTriangleArea()
    {
        var triangle = new Triangle(3, 4, 5, 3, 4);
        Assert.AreEqual(6, triangle.CalculateArea());
    }

    [TestMethod]
    public void TestTrianglePerimeter()
    {
        var triangle = new Triangle(3, 4, 5, 3, 4);
        Assert.AreEqual(12, triangle.CalculatePerimeter());
    }
}