using System;
using System.Collections.Generic;
using System.Text;

namespace SDT621_PM04.Class
{
    public class PAYE
    {
        public double CalculatePAYE(double grossPay)
        {
            if (grossPay <= 10000)
            {
                return grossPay * 0.1; 
            }
            else if (grossPay <= 20000)
            {
                return grossPay * 0.15; 
            }
            else
            {
                return grossPay * 0.2; 
            }
        }
    }
}
