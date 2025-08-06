using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shapes;

[TestClass]
public class RectangleTests
{
    [TestMethod]
    public void TestRectangleArea()
    {
        var rectangle = new Rectangle(4, 5);
        Assert.AreEqual(20, rectangle.CalculateArea());
    }

    [TestMethod]
    public void TestRectanglePerimeter()
    {
        var rectangle = new Rectangle(4, 5);
        Assert.AreEqual(18, rectangle.CalculatePerimeter());
    }
}