using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Staj2
{
    public class PartTimeEmployee : Employee
    {
        public double WorkingHour { get; set; }
        public double HourlySalary { get; set; }

        public double Prim
        {
            get
            {
                double baseSalary = WorkingHour * HourlySalary;

                if (SellCount > 0 && SellCount < 100000)
                    return baseSalary * 0.01;
                else if (SellCount >= 100000 && SellCount < 250000)
                    return baseSalary * 0.02;
                else
                    return baseSalary * 0.03;
            }
        }
        public double Salary
        {
            get
            {
                double baseSalary = WorkingHour * HourlySalary;
                return baseSalary + Prim;
            }
        }
        public string GetInfo()
        {
            return $"{FirstName} {LastName} - Time: {WorkingHour} - HourlySalary: {HourlySalary}- Sell: {SellCount}- Prim: {Prim}- Salary: {Salary}";
        }
    }

}
