using _20260122_UnitTestsDemo;

namespace MyTestProject
{
    [TestClass]
    public sealed class TestCalc
    {
        [TestMethod]
        public void TestAddPosiveNumbers()
        {
            // Arrange
            Calc c = new Calc();

            int a = 10;
            int b = 12;
            int expected = 22;
            // Act
            int result = c.Add(a, b);
            // Assert
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void TestAddNegativeNumbers()
        {
            // Arrange
            Calc c = new Calc();

            int a = -10;
            int b = -12;
            int expected = -22;
            // Act
            int result = c.Add(a, b);
            // Assert
            Assert.AreEqual(expected, result);
        }
    }
}
