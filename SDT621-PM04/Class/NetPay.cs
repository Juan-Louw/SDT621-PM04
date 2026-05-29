using System;
using System.Collections.Generic;
using System.Text;

namespace SDT621_PM04.Class
{
    public class NetPay
    {
        public double CalculateNetPay(double grossPay, double paye, double uif, double memberShipFee)
        {
            return grossPay - (paye + uif + memberShipFee);
        }
    }
}
