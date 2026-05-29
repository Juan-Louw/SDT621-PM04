using System;
using System.Collections.Generic;
using System.Text;

namespace SDT621_PM04.Class
{
    public class MemberShipFee
    {
        public double CalculateMemberShipFee(double grossPay)
        {
            return grossPay * 0.13;
        }
    }
}
