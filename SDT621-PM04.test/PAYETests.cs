using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SDT621_PM04.test
{
    [TestClass]
    public class PAYETests
    {
        [TestMethod]
        public void CalculatePAYE_ReturnsExpectedPAYE()
        {
            var paye = new PAYE();
            double result = paye.CalculatePAYE(1000);
            double expected = 1000 * 0.2;
            Assert.AreEqual(expected, result);
        }
    }

    public class PAYE
    {
        public double CalculatePAYE(double basicSalary)
        {
            return basicSalary * 0.2;
        }
    }
}
