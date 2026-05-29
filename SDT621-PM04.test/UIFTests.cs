using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SDT621_PM04.test
{
    [TestClass]
    public class UIFTests
    {
        [TestMethod]
        public void CalculateUIF_ReturnsExpectedUIF()
        {
            var uif = new UIF();
            double result = uif.CalculateUIF(1000);
            double expected = 1000 * 0.062;
            Assert.AreEqual(expected, result);
        }
    }

    public class UIF
    {
        public double CalculateUIF(double basicSalary)
        {
            return basicSalary * 0.062;
        }
    }
}
