using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SDT621_PM04.test
{
    [TestClass]
    public class GrossPayTests
    {
        [TestMethod]
        public void CalculateGrossPay_ReturnsExpectedGrossPay()
        {
            var grossPay = new GrossPay();
            double result = grossPay.CalculateGrossPay(10, 950);
            double expected = 10 * 950;
            Assert.AreEqual(expected, result);
        }
    }

    public class GrossPay
    {
        public double CalculateGrossPay(double hoursWorked, double hourlyRate)
        {
            return hoursWorked * hourlyRate;
        }
    }
}
