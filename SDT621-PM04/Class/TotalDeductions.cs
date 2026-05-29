using System;
using System.Collections.Generic;
using System.Text;

namespace SDT621_PM04.Class
{
    public class TotalDeductions
    {
        public static double CalculateTotalDeductions(double pAYE, double uIF, double membershipFee)
        {
            return pAYE + uIF + membershipFee;
        }
    }
}
