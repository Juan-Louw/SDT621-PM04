using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SDT621_PM04.test
{
    [TestClass]
    public class NetPayTests
    {
        [TestMethod]
        public void CalculateNetPay_ReturnsExpectedNetPay()
        {
            var netPay = new NetPay();
            double result = netPay.CalculateNetPay(1000);
            double expected = 1000 - (1000 * 0.05) - (1000 * 0.062) - (1000 * 0.2);
            Assert.AreEqual(expected, result);
        }
    }

    public class NetPay
    {
        public double CalculateNetPay(double basicSalary)
        {
            double membershipFee = new MemberShipFee().CalculateMemberShipFee(basicSalary);
            double uif = new UIF().CalculateUIF(basicSalary);
            double paye = new PAYE().CalculatePAYE(basicSalary);
            return basicSalary - membershipFee - uif - paye;
        }
    }
}
