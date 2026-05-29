using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SDT621_PM04.test
{
    [TestClass]
    public class MemberShipFeeTests
    {
        [TestMethod]
        public void CalculateMemberShipFee_ReturnsExpectedFee()
        {
            var membershipFee = new MemberShipFee();
            double result = membershipFee.CalculateMemberShipFee(1000);
            double expected = 1000 * 0.05;
            Assert.AreEqual(expected, result);
        }
    }

    public class MemberShipFee
    {
        public double CalculateMemberShipFee(double basicSalary)
        {
            return basicSalary * 0.05;
        }
    }
}
