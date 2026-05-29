using System;
using System.Collections.Generic;
using System.Text;

namespace SDT621_PM04.Class
{
    public class GrossPay
    {
        public double CalculateGrossPay(double hoursWorked, double hourlyRate)
        {
            return hoursWorked * hourlyRate;
        }
    }
}
