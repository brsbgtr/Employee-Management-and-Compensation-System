using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Staj2
{
    public class FullTimeEmployee : Employee
    {
        public double MonthlySalary { get; set; }

        public double Prim
        {
            get
            {
                if (SellCount > 0 && SellCount < 100000)
                    return MonthlySalary * 0.02;
                else if (SellCount >= 100000 && SellCount < 250000)
                    return MonthlySalary * 0.04;
                else
                    return MonthlySalary * 0.06;
            }
        }

        public double Salary
        {
            get
            {
                return MonthlySalary + Prim;
            }
        }

        public string GetInfo()
        {
            return $"{FirstName} {LastName} - MonthlySalary: {MonthlySalary}- Sell: {SellCount}- Prim: {Prim}- Salary: {Salary}";
        }
    }
}
