using System;

namespace ContractorApp
{
    public class Subcontractor : Contractor
    {
        public int Shift { get; set; }          // 1 = Day, 2 = Night
        public double HourlyPayRate { get; set; }

        public Subcontractor() : base()
        {
        }

        public Subcontractor(
            string name,
            string number,
            string startDate,
            int shift,
            double hourlyPayRate)
            : base(name, number, startDate)
        {
            Shift = shift;
            HourlyPayRate = hourlyPayRate;
        }

        public float CalculatePay(double hoursWorked)
        {
            double totalPay = hoursWorked * HourlyPayRate;

            // Night-shift workers receive 3% additional pay.
            if (Shift == 2)
            {
                totalPay *= 1.03;
            }

            return (float)totalPay;
        }
    }
}
